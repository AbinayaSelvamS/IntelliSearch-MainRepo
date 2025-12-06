using Serilog;
using Serilog.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;   
using Serilog.Formatting.Compact;

namespace IntelliSearch.Api.Extensions
{
    public static class LoggingExtensions
    {
        public static IHostBuilder ConfigureSerilogLogging(this IHostBuilder hostBuilder)
        {
            return hostBuilder.UseSerilog((context, config) =>
            {
                Directory.CreateDirectory("logs"); // folder exists

                config
                    .ReadFrom.Configuration(context.Configuration)
                    .Enrich.FromLogContext()
                    .Enrich.WithMachineName()
                    .Enrich.WithThreadId()
                    .WriteTo.Console()
                    .WriteTo.File(
                        path: "logs/intellisearch-.log",
                        rollingInterval: RollingInterval.Day,
                        shared: true
                    );
            });
        }
    }
}
