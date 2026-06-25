using System.Linq.Expressions;
using System.Reflection;

namespace WebMapper
{
    /// <summary>
    /// Core mapper engine for a TSource → TDestination pair.
    /// Compiles getters/setters once at config time via Expression trees.
    /// </summary>
    public class Mapper<TSource, TDestination> where TDestination : new()
    {
        private readonly List<Action<TSource, TDestination>> _mappings = new();

        // ── ForMember ─────────────────────────────────────────────────────────
        /// <summary>
        /// Begin fluent member mapping.
        /// Usage: .ForMember(dest => dest.FullName).MapFrom(src => src.Name)
        /// </summary>
        public MemberMapper<TSource, TDestination, TTarget> ForMember<TTarget>(
            Expression<Func<TDestination, TTarget>> destMember)
            => new(this, destMember);

        // ── AutoMapProperties ─────────────────────────────────────────────────
        /// <summary>
        /// Auto-maps properties with matching name and compatible type.
        /// Always call this BEFORE ForMember() so custom mappings override.
        /// </summary>
        public Mapper<TSource, TDestination> AutoMapProperties()
        {
            var srcProps = typeof(TSource)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead);

            var destProps = typeof(TDestination)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite)
                .ToDictionary(p => p.Name);

            foreach (var srcProp in srcProps)
            {
                if (!destProps.TryGetValue(srcProp.Name, out var destProp)) continue;
                if (!destProp.PropertyType.IsAssignableFrom(srcProp.PropertyType)) continue;

                var getter = BuildGetter(srcProp);
                var setter = BuildSetter(destProp);

                _mappings.Add((src, dest) =>
                {
                    try   { setter(dest, getter(src)); }
                    catch (NullReferenceException) { setter(dest, default); }
                });
            }
            return this;
        }

        internal Mapper<TSource, TDestination> AddMapping(
            Action<TSource, TDestination> mapping)
        {
            _mappings.Add(mapping);
            return this;
        }

        // ── Map ───────────────────────────────────────────────────────────────
        public TDestination Map(TSource source)
        {
            if (source == null) return default!;
            var dest = new TDestination();
            foreach (var mapping in _mappings)
                mapping(source, dest);
            return dest;
        }

        // ── MapList ───────────────────────────────────────────────────────────
        public List<TDestination> MapList(IEnumerable<TSource> sources)
            => sources?.Select(Map).ToList() ?? new();

        // ── Compiled getter — PropertyInfo → Func<TSource, object> ───────────
        private static Func<TSource, object> BuildGetter(PropertyInfo prop)
        {
            var param   = Expression.Parameter(typeof(TSource), "src");
            var access  = Expression.Property(param, prop);
            var convert = Expression.Convert(access, typeof(object));
            return Expression.Lambda<Func<TSource, object>>(convert, param).Compile();
        }

        // ── Compiled setter — PropertyInfo → Action<TDest, object> ───────────
        private static Action<TDestination, object> BuildSetter(PropertyInfo prop)
        {
            var destParam  = Expression.Parameter(typeof(TDestination), "dest");
            var valueParam = Expression.Parameter(typeof(object), "value");
            var convert    = Expression.Convert(valueParam, prop.PropertyType);
            var assign     = Expression.Assign(Expression.Property(destParam, prop), convert);
            return Expression.Lambda<Action<TDestination, object>>(
                assign, destParam, valueParam).Compile();
        }
    }
}
