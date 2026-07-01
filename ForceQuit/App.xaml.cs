using System.Windows;
using ForceQuit.Config;
using ForceQuit.Services;
using Application = System.Windows.Application;

namespace ForceQuit;

public partial class App : Application
{
    private TrayIconManager? _trayIconManager;
    private ProcessWatcherService? _watcher;
    private SessionOrchestrator? _orchestrator;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            LogCrash(args.Exception);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            LogCrash(args.ExceptionObject as Exception);
        };

        var watchList = GameWatchList.Load();

        _watcher = new ProcessWatcherService(watchList);
        _orchestrator = new SessionOrchestrator(_watcher);
        _trayIconManager = new TrayIconManager(watchList, _orchestrator.StartManualSession);
        _orchestrator.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _watcher?.Dispose();
        _trayIconManager?.Dispose();
        base.OnExit(e);
    }

    private static void LogCrash(Exception? ex)
    {
        try
        {
            var logDir = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ForceQuit");
            System.IO.Directory.CreateDirectory(logDir);
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(logDir, "crash.log"),
                $"{DateTime.Now:O}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (System.IO.IOException)
        {
        }
    }
}
