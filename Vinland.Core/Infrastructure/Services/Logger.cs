using System.Globalization;
using Serilog;
using Serilog.Core;
using Serilog.Enrichers.CallerInfo;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

namespace Vinland.Core.Infrastructure.Services;

public static class Logger
{
    private const string LOG_FILE_TEMPLATE = "logs/game-.log";

    public static ILogger Configure()
    {
#if DEBUG
        const bool isDebug = true;
#else
        const bool isDebug = false;
#endif

        var minimumLevel = isDebug ? LogEventLevel.Debug : LogEventLevel.Information;

        var logger = new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)

            // Enrichers
            .Enrich.WithThreadId()
            .Enrich.FromLogContext()
            .Enrich.With<ThreadNameEnricher>()
            // .Enrich.With<GameTickEnricher>()
            .Enrich.WithCallerInfo(        includeFileInfo: true,      // добавить имя файла и номер строки
                assemblyPrefix: "Vinland.", // префикс сборок вашего проекта
                filePathDepth: 1            // (опционально) глубина пути к файлу
                    )
            
            .WriteTo.Console(
                theme: AnsiConsoleTheme.Code,
                applyThemeToRedirectedOutput: true,
                outputTemplate:
                "{Timestamp:HH:mm:ss} [{Level:u3}] [{SourceFile}] {Method}: {Message:lj}{NewLine}{Exception}"
            )
            
            // Main Log
            .WriteTo.Async(a => a.File(
                LOG_FILE_TEMPLATE,
                formatProvider: CultureInfo.InvariantCulture,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                fileSizeLimitBytes: 10 * 1024 * 1024, // 10 MB
                shared: false,
                outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] [{SourceContext}] {Method} ({LineNumber}): {Message:lj}{NewLine}{Exception}"
                ))

            // Error Log
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Error || e.Level == LogEventLevel.Fatal)
                .WriteTo.File("logs/errors-.txt", rollingInterval: RollingInterval.Day))
            .CreateLogger();

        // Global logger
        Log.Logger = logger;
        return logger;
    }

    public static void FlushAndClose()
    {
        Log.CloseAndFlush();
    }
}

// Custom Enricher for thread name
public class ThreadNameEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var name = Thread.CurrentThread.Name ?? $"Thread-{Environment.CurrentManagedThreadId}";
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ThreadName", name));
    }
}