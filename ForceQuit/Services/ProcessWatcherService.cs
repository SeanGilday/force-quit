using System.Diagnostics;
using System.Windows.Threading;
using ForceQuit.Config;

namespace ForceQuit.Services;

/// <summary>
/// Polls the watched executable names for newly launched or exited processes.
/// Only ever considers one "active session" pid at a time; other watched
/// processes detected while a session is active are ignored until it ends.
/// </summary>
public class ProcessWatcherService : IDisposable
{
    private readonly GameWatchList _watchList;
    private readonly DispatcherTimer _timer;
    private readonly HashSet<int> _knownPids = new();
    private int? _activeSessionPid;

    public event Action<string, int>? GameProcessDetected;
    public event Action? ActiveGameProcessExited;

    public ProcessWatcherService(GameWatchList watchList)
    {
        _watchList = watchList;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _timer.Tick += (_, _) => Poll();
    }

    public void Start() => _timer.Start();

    public void SetActiveSession(int pid) => _activeSessionPid = pid;

    public void ClearActiveSession() => _activeSessionPid = null;

    private void Poll()
    {
        var currentPids = new HashSet<int>();

        foreach (var exeName in _watchList.ExeNames)
        {
            Process[] processes;
            try
            {
                processes = Process.GetProcessesByName(exeName);
            }
            catch (InvalidOperationException)
            {
                continue;
            }

            foreach (var process in processes)
            {
                currentPids.Add(process.Id);
                if (_knownPids.Add(process.Id) && _activeSessionPid == null)
                {
                    GameProcessDetected?.Invoke(exeName, process.Id);
                }

                process.Dispose();
            }
        }

        var exitedPids = _knownPids.Where(pid => !currentPids.Contains(pid)).ToList();
        foreach (var pid in exitedPids)
        {
            _knownPids.Remove(pid);
            if (_activeSessionPid == pid)
            {
                _activeSessionPid = null;
                ActiveGameProcessExited?.Invoke();
            }
        }
    }

    public void Dispose() => _timer.Stop();
}
