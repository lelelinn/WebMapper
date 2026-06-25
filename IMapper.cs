namespace WebMapper
{
    /// <summary>
    /// Core mapping interface. Inject this everywhere via DI.
    /// Registered as Singleton via AddWebMapper() in Program.cs.
    /// </summary>
    public interface IMapper
    {
        /// <summary>Map single TSource to TDest.</summary>
        TDest Map<TSource, TDest>(TSource source)
            where TDest : new();

        /// <summary>Map IEnumerable of TSource to List of TDest.</summary>
        List<TDest> MapList<TSource, TDest>(IEnumerable<TSource> source)
            where TDest : new();
    }
}
