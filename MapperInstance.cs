namespace WebMapper
{
    /// <summary>
    /// Runtime IMapper implementation.
    /// Singleton — holds all compiled maps for the app lifetime.
    /// </summary>
    internal class MapperInstance : IMapper
    {
        private readonly Dictionary<(Type, Type), object> _maps;

        internal MapperInstance(Dictionary<(Type, Type), object> maps)
        {
            if (maps == null || maps.Count == 0)
                throw new ArgumentException(
                    "MapperInstance requires at least one registered map.");
            _maps = maps;
        }

        // ── Map single ────────────────────────────────────────────────────────
        public TDest Map<TSource, TDest>(TSource source)
            where TDest : new()
            => GetMapper<TSource, TDest>().Map(source);

        // ── Map list ──────────────────────────────────────────────────────────
        public List<TDest> MapList<TSource, TDest>(IEnumerable<TSource> source)
            where TDest : new()
            => GetMapper<TSource, TDest>().MapList(source);

        // ── GetMapper ─────────────────────────────────────────────────────────
        private Mapper<TSource, TDest> GetMapper<TSource, TDest>()
            where TDest : new()
        {
            var key = (typeof(TSource), typeof(TDest));

            if (!_maps.TryGetValue(key, out var mapper))
            {
                var registered = string.Join("\n  ",
                    _maps.Keys.Select(k => $"{k.Item1.Name} → {k.Item2.Name}"));

                throw new InvalidOperationException(
                    $"No map registered: {typeof(TSource).Name} → {typeof(TDest).Name}\n" +
                    $"Registered maps:\n  {registered}\n" +
                    $"Tip: Call CreateMap<{typeof(TSource).Name}, {typeof(TDest).Name}>()" +
                    $" inside your MapperProfile constructor.");
            }

            return (Mapper<TSource, TDest>)mapper;
        }
    }
}
