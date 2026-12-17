using DailySpeak.Domain.Interfaces.Services;
using DailySpeak.Infra.Logging;
using DailySpeak.Infra.Mapping;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace DailySpeak.Infra.Extensions
{
    public static class InfraServiceRegistration
    {
        public static IServiceCollection AddInfraServices(this IServiceCollection services) { 

            Log.Logger = SerilogConfigurator.Configure();

            services.AddAutoMapper(typeof(EntityMappingProfile));
            services.AddSingleton<ILoggerService, SerilogLoggerService>();
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.ClearProviders();
                loggingBuilder.AddSerilog(dispose: true);
            });

            return services;
        }
    }
}
