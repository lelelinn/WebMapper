using Microsoft.Extensions.DependencyInjection;

namespace WebMapper.Extensions
{
    /// <summary>
    /// IServiceCollection extension for clean DI registration.
    /// </summary>
    public static class MapperServiceExtensions
    {
        /// <summary>
        /// Register WebMapper IMapper as Singleton.
        ///
        /// Usage in Program.cs:
        ///   builder.Services.AddWebMapper(cfg => cfg
        ///       .AddProfile&lt;ReportMapper&gt;()
        ///       .AddProfile&lt;AnotherMapper&gt;());
        /// </summary>
        public static IServiceCollection AddWebMapper(
            this IServiceCollection services,
            Action<MapperConfiguration> configure)
        {
            services.AddSingleton<IMapper>(_ =>
                MapperConfiguration.Build(configure));

            return services;
        }
    }
}
