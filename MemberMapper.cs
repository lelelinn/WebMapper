using System.Linq.Expressions;

namespace WebMapper
{
    /// <summary>
    /// Fluent builder returned by Mapper.ForMember().
    /// Completes via .MapFrom(src => src.Property).
    /// BuildSetter compiles ONCE at config time — not per Map() call.
    /// </summary>
    public class MemberMapper<TSource, TDestination, TTarget>
        where TDestination : new()
    {
        private readonly Mapper<TSource, TDestination> _mapper;
        private readonly Expression<Func<TDestination, TTarget>> _destMember;

        public MemberMapper(
            Mapper<TSource, TDestination> mapper,
            Expression<Func<TDestination, TTarget>> destMember)
        {
            _mapper     = mapper;
            _destMember = destMember;
        }

        /// <summary>
        /// Provide source expression for this member.
        /// Returns parent Mapper to allow further chaining.
        /// </summary>
        public Mapper<TSource, TDestination> MapFrom(Func<TSource, TTarget> srcExpression)
        {
            var setter = BuildSetter(_destMember); // compiled once

            _mapper.AddMapping((src, dest) =>
            {
                try   { setter(dest, srcExpression(src)); }
                catch (NullReferenceException) { setter(dest, default); }
            });

            return _mapper;
        }

        // ── Compiled setter from Expression<Func<TDest, TTarget>> ─────────────
        private static Action<TDestination, TTarget> BuildSetter(
            Expression<Func<TDestination, TTarget>> memberExpr)
        {
            var member     = (MemberExpression)memberExpr.Body;
            var destParam  = Expression.Parameter(typeof(TDestination), "dest");
            var valueParam = Expression.Parameter(typeof(TTarget), "value");
            var assign     = Expression.Assign(
                Expression.MakeMemberAccess(destParam, member.Member), valueParam);
            return Expression.Lambda<Action<TDestination, TTarget>>(
                assign, destParam, valueParam).Compile();
        }
    }
}
