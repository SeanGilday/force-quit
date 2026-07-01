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

        var watchList = GameWatchList.Load();

        _trayIconManager = new TrayIconManager(watchList);
        _watcher = new ProcessWatcherService(watchList);
        _orchestrator = new SessionOrchestrator(_watcher);
        _orchestrator.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _watcher?.Dispose();
        _trayIconManager?.Dispose();
        base.OnExit(e);
    }
}
