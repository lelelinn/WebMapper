namespace WebMapper
{
    /// <summary>
    /// Collects all MapperProfiles and builds the final IMapper.
    ///
    /// Usage:
    ///   var config = new MapperConfiguration(cfg => cfg
    ///       .AddProfile&lt;ReportMapper&gt;()
    ///       .AddProfile&lt;AnotherMapper&gt;());
    ///   var mapper = config.CreateMapper();
    ///
    /// Or use the static shorthand:
    ///   IMapper mapper = MapperConfiguration.Build(cfg => cfg
    ///       .AddProfile&lt;ReportMapper&gt;());
    /// </summary>
    public class MapperConfiguration
    {
        private readonly Dictionary<(Type, Type), object> _maps = new();
        private bool _built = false;

        public MapperConfiguration(Action<MapperConfiguration> configure)
        {
            configure(this); // AddProfile calls happen here
        }

        // ── AddProfile<T> ─────────────────────────────────────────────────────
        /// <summary>
        /// Register a profile by type. Chains — call multiple times.
        /// Must be called BEFORE CreateMapper().
        /// </summary>
        public MapperConfiguration AddProfile<TProfile>()
            where TProfile : MapperProfile, new()
        {
            if (_built)
                throw new InvalidOperationException(
                    $"Cannot call AddProfile<{typeof(TProfile).Name}>() " +
                    $"after CreateMapper() has been called.");

            var profile = new TProfile();
            MergeMaps(profile);
            return this;
        }

        // ── AddProfile(instance) ──────────────────────────────────────────────
        /// <summary>
        /// Register a profile by instance.
        /// Use when profile needs constructor arguments.
        /// </summary>
        public MapperConfiguration AddProfile(MapperProfile profile)
        {
            if (_built)
                throw new InvalidOperationException(
                    "Cannot call AddProfile() after CreateMapper() has been called.");

            MergeMaps(profile);
            return this;
        }

        // ── MergeMaps ─────────────────────────────────────────────────────────
        private void MergeMaps(MapperProfile profile)
        {
            var maps = profile.GetMaps();

            if (maps.Count == 0)
                throw new InvalidOperationException(
                    $"Profile '{profile.GetType().Name}' has 0 maps. " +
                    $"Ensure CreateMap<>() is called inside the constructor.");

            foreach (var (key, mapper) in maps)
                _maps[key] = mapper;
        }

        // ── CreateMapper ──────────────────────────────────────────────────────
        /// <summary>
        /// Builds the IMapper instance. Always call LAST after all AddProfile().
        /// </summary>
        public IMapper CreateMapper()
        {
            if (_maps.Count == 0)
                throw new InvalidOperationException(
                    "No maps registered. Call AddProfile() before CreateMapper().");

            _built = true;
            return new MapperInstance(_maps);
        }

        // ── Static Build shorthand ────────────────────────────────────────────
        /// <summary>
        /// Shorthand to build IMapper in one call.
        /// Recommended for Program.cs registration.
        /// </summary>
        public static IMapper Build(Action<MapperConfiguration> configure)
        {
            var config = new MapperConfiguration(configure);
            return config.CreateMapper();
        }
    }
}
