using System.Diagnostics;
using ForceQuit.Dialogs;
using ForceQuit.Widget;

namespace ForceQuit.Services;

/// <summary>
/// Coordinates the watcher, session state, dialogs and overlay windows into
/// the end-to-end ForceQuit flow.
/// </summary>
public class SessionOrchestrator
{
    private const int CountdownSeconds = 5;

    private readonly ProcessWatcherService _watcher;

    private SessionManager? _session;
    private ProgressWidgetWindow? _widget;
    private LimitReachedBannerWindow? _banner;

    public SessionOrchestrator(ProcessWatcherService watcher)
    {
        _watcher = watcher;
        _watcher.GameProcessDetected += OnGameProcessDetected;
        _watcher.ActiveGameProcessExited += OnActiveGameProcessExited;
    }

    public void Start() => _watcher.Start();

    /// <summary>
    /// Starts a session for a game that's already running, bypassing the
    /// enable prompt (and the watch list) since the user explicitly asked
    /// for it via the tray menu.
    /// </summary>
    public void StartManualSession()
    {
        if (_session != null)
        {
            System.Windows.MessageBox.Show(
                "A ForceQuit session is already active.", "ForceQuit",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        var picker = new ProcessPickerDialog();
        if (picker.ShowDialog() != true || picker.SelectedProcessId == null || picker.SelectedProcessName == null)
        {
            return;
        }

        BeginSession(picker.SelectedProcessName, picker.SelectedProcessId.Value);
    }

    private void OnGameProcessDetected(string exeName, int pid)
    {
        var enableDialog = new EnableSessionDialog(exeName);
        if (enableDialog.ShowDialog() != true || !enableDialog.Enabled)
        {
            return;
        }

        BeginSession(exeName, pid);
    }

    private void BeginSession(string gameName, int pid)
    {
        var countDialog = new GameCountDialog();
        if (countDialog.ShowDialog() != true)
        {
            return;
        }

        _session = new SessionManager(pid, gameName, countDialog.GameCount);
        _session.ProgressChanged += OnProgressChanged;
        _session.LimitReached += OnLimitReached;

        _watcher.SetActiveSession(pid);

        _widget = new ProgressWidgetWindow();
        _widget.IncrementRequested += OnIncrementRequested;
        _widget.CountdownCompleted += OnCountdownCompleted;
        _widget.AbortClicked += OnAbortClicked;
        _widget.Show();
        _widget.UpdateProgress(0, _session.Limit);
    }

    private void OnIncrementRequested()
    {
        _session?.IncrementCompleted();
    }

    private void OnProgressChanged(int completed, int limit)
    {
        _widget?.UpdateProgress(completed, limit);
    }

    private void OnLimitReached()
    {
        _widget?.ShowLimitReachedCountdown(CountdownSeconds);
    }

    private void OnCountdownCompleted()
    {
        if (_session != null)
        {
            TryKillProcess(_session.Pid);
        }

        EndSession();
    }

    private void OnAbortClicked()
    {
        _widget?.Close();
        _widget = null;

        _banner = new LimitReachedBannerWindow();
        _banner.Show();
    }

    private void OnActiveGameProcessExited()
    {
        _widget?.Close();
        _widget = null;
        _banner?.Close();
        _banner = null;
        _session = null;
    }

    private void EndSession()
    {
        _widget?.Close();
        _widget = null;
        _banner?.Close();
        _banner = null;
        _session = null;
        _watcher.ClearActiveSession();
    }

    private static void TryKillProcess(int pid)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            if (!process.HasExited)
            {
                process.Kill();
            }
        }
        catch (ArgumentException)
        {
            // Process already exited.
        }
        catch (InvalidOperationException)
        {
            // Process already exited.
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // Access denied (e.g. elevated game process) - nothing more we can do.
        }
    }
}
