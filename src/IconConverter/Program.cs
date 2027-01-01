using System.Text.Json;
using IconConverter.Conversion;
using IconConverter.Core.Conversion;
using IconConverter.Settings;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using Velopack;

namespace IconConverter;

internal static class Program
{
#if DEBUG
    internal static string DisplayName => "Icon Converter (Debug build)";
#else
    internal static string DisplayName =>
        $"Icon Converter v{typeof(Program).Assembly.GetName().Version!.ToString(3)}";
#endif

    [STAThread]
    private static void Main()
    {
        VelopackApp.Build().SetAutoApplyOnStartup(autoApply: false).Run();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        ApplicationConfiguration.Initialize();
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        if (string.IsNullOrEmpty(local))
        {
            Warn(
                "Windows could not locate your local application data folder. Settings and logs are disabled."
            );
            Application.Run(new MainForm());
            return;
        }

        string directory = Path.Combine(local, "IconConverter");
        using var loggerFactory = CreateLoggerFactory(directory);
        var logger = loggerFactory.CreateLogger<MainForm>();
        var store = new SettingsService(directory);
        Application.ThreadException += (_, args) =>
        {
            ReportFatal(logger, args.Exception);
            Application.Exit();
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                LogFatal(logger, exception);
            }
        };

        try
        {
            logger.LogInformation("IconConverter started");
            Run(store, logger);
            logger.LogInformation("IconConverter stopped");
        }
        catch (Exception exception)
        {
            ReportFatal(logger, exception);
        }
    }

    private static void LogFatal(Microsoft.Extensions.Logging.ILogger logger, Exception exception)
    {
        var trace = new System.Diagnostics.StackTrace(exception, fNeedFileInfo: false);
        logger.LogCritical(
            message: "Unhandled {ExceptionType} at {Stack}",
            args: [exception.GetType().Name, trace.ToString()]
        );
    }

    private static void ReportFatal(
        Microsoft.Extensions.Logging.ILogger logger,
        Exception exception
    )
    {
        LogFatal(logger, exception);
        Environment.ExitCode = 1;
        Warn(
            "IconConverter encountered an unexpected error and must close. Restart the application and try again."
        );
    }

    private static ILoggerFactory CreateLoggerFactory(string directory)
    {
        try
        {
            var logs = Directory.CreateDirectory(Path.Combine(directory, "Logs"));
            const long maxLogBytes = 5 * 1024 * 1024;
            var logger = new LoggerConfiguration()
                .WriteTo.File(
                    path: Path.Combine(logs.FullName, "iconconverter-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileTimeLimit: TimeSpan.FromDays(7),
                    retainedFileCountLimit: 14,
                    fileSizeLimitBytes: maxLogBytes,
                    rollOnFileSizeLimit: true,
                    shared: true
                )
                .CreateLogger();

            return new SerilogLoggerFactory(logger, dispose: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Warn(
                "The local log folder is unavailable. Diagnostic logging is disabled for this session."
            );
            return Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
        }
    }

    private static void Run(SettingsService store, ILogger<MainForm> logger)
    {
        ApplicationSettings settings;
        bool canSave = true;

        try
        {
            settings = store.Load();
        }
        catch (Exception exception)
            when (exception
                    is IOException
                        or UnauthorizedAccessException
                        or InvalidDataException
                        or JsonException
                        or NotSupportedException
            )
        {
            logger.LogWarning("Settings unavailable: {ExceptionType}", exception.GetType().Name);
            settings = new ApplicationSettings();
            canSave = false;
            string reason = exception switch
            {
                NotSupportedException => "This version cannot read the saved settings format.",
                InvalidDataException or JsonException => "The saved settings are invalid.",
                _ => "The settings file could not be read.",
            };

            Warn(
                $"{reason} Defaults will be used for this session. The original file is unchanged. Check %LOCALAPPDATA%\\IconConverter\\settings.json."
            );
        }

        using var form = new MainForm(
            converter: new IconConversionService(),
            preferences: settings,
            logger: logger
        );
        Application.Run(form);

        if (Environment.ExitCode != 0)
        {
            return;
        }

        try
        {
            if (canSave)
            {
                store.Save(settings);
            }
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            logger.LogError("Saving settings failed: {ExceptionType}", exception.GetType().Name);
            Warn(
                "Your preferences could not be saved. Check available disk space and write access to the IconConverter settings folder."
            );
        }

        form.ApplyScheduledUpdate();
    }

    private static void Warn(string message)
    {
        MessageBox.Show(
            text: message,
            caption: "IconConverter",
            buttons: MessageBoxButtons.OK,
            icon: MessageBoxIcon.Warning
        );
    }
}
