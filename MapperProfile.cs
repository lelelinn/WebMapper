namespace WebMapper
{
    /// <summary>
    /// Base class for all mapper profiles.
    /// Inherit and call CreateMap() inside the constructor.
    ///
    /// Rules:
    ///   1. Always call CreateMap() inside the constructor — not a method.
    ///   2. Register child maps BEFORE parent maps that delegate to them.
    ///   3. Call AutoMapProperties() BEFORE ForMember() so custom maps override.
    /// </summary>
    public abstract class MapperProfile
    {
        private readonly Dictionary<(Type, Type), object> _maps = new();

        // ── CreateMap ─────────────────────────────────────────────────────────
        /// <summary>
        /// Register a TSource → TDest mapping.
        /// Returns Mapper to allow .AutoMapProperties() / .ForMember() chaining.
        /// </summary>
        protected Mapper<TSource, TDest> CreateMap<TSource, TDest>()
            where TDest : new()
        {
            var mapper = new Mapper<TSource, TDest>();
            _maps[(typeof(TSource), typeof(TDest))] = mapper;
            return mapper;
        }

        // ── GetMapper ─────────────────────────────────────────────────────────
        /// <summary>
        /// Retrieve a previously registered mapper for child/nested delegation.
        /// Call this inside ForMember().MapFrom() to map nested objects.
        /// Child map must be registered via CreateMap BEFORE calling GetMapper.
        /// </summary>
        protected Mapper<TSource, TDest> GetMapper<TSource, TDest>()
            where TDest : new()
        {
            var key = (typeof(TSource), typeof(TDest));
            if (_maps.TryGetValue(key, out var mapper))
                return (Mapper<TSource, TDest>)mapper;

            throw new InvalidOperationException(
                $"No map registered for {typeof(TSource).Name} → {typeof(TDest).Name}. " +
                $"Ensure CreateMap<{typeof(TSource).Name}, {typeof(TDest).Name}>() " +
                $"is called BEFORE GetMapper in the constructor.");
        }

        // ── GetMaps — exposes maps to MapperConfiguration ─────────────────────
        protected internal IReadOnlyDictionary<(Type, Type), object> GetMaps() => _maps;
    }
}
