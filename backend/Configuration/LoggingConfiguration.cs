using Serilog;
using Serilog.Events;

namespace ShipmentManagementApi.Configuration
{
    public static class LoggingConfiguration
    {
        public static void ConfigureSerilog()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.File("logs/api-.txt", 
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        public static void AddRequestResponseLogging(this WebApplication app)
        {
            app.Use(async (context, next) =>
            {
                Log.Information("Request: {Method} {Path} {QueryString}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Request.QueryString);
                
                await next();
                
                Log.Information("Response: {StatusCode}", context.Response.StatusCode);
            });
        }

        public static void LogApplicationLifecycle(Action runAction)
        {
            try
            {
                Log.Information("Starting web application");
                runAction();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
