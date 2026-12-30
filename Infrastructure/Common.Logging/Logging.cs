using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Sinks.Elasticsearch;

namespace Common.Logging;

public static class Logging
{
    public static void ConfigureLogger(HostBuilderContext context, LoggerConfiguration loggerConfiguration)
    {
        var environment = context.HostingEnvironment;

        loggerConfiguration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("ApplicationName", environment.ApplicationName)
            .Enrich.WithProperty("EnvironmentName", environment.EnvironmentName)
            .Enrich.WithExceptionDetails()
            .WriteTo.Console();

        if (environment.IsDevelopment())
        {
            loggerConfiguration
                .MinimumLevel.Override("Catalog", LogEventLevel.Debug)
                .MinimumLevel.Override("Basket", LogEventLevel.Debug)
                .MinimumLevel.Override("Ordering", LogEventLevel.Debug)
                .MinimumLevel.Override("Discount", LogEventLevel.Debug);
        }

        var elasticUrl = context.Configuration.GetValue<string>("ElasticConfiguration:Uri");
        if (!string.IsNullOrEmpty(elasticUrl))
        {
            loggerConfiguration.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticUrl))
            {
                AutoRegisterTemplate = true,
                AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv8,
                IndexFormat = "ecommerce-logs-{0:yyy.MM.dd}",
                MinimumLogEventLevel = LogEventLevel.Debug
            });

        }
    }
}
