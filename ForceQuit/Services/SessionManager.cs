namespace ForceQuit.Services;

/// <summary>Tracks the progress of a single watched-game session.</summary>
public class SessionManager
{
    public int Pid { get; }
    public string GameName { get; }
    public int Limit { get; }
    public int Completed { get; private set; }

    public event Action<int, int>? ProgressChanged;
    public event Action? LimitReached;

    public SessionManager(int pid, string gameName, int limit)
    {
        Pid = pid;
        GameName = gameName;
        Limit = limit;
    }

    public void IncrementCompleted()
    {
        if (Completed >= Limit)
        {
            return;
        }

        Completed++;
        ProgressChanged?.Invoke(Completed, Limit);

        if (Completed >= Limit)
        {
            LimitReached?.Invoke();
        }
    }
}
