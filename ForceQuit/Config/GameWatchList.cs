using System.IO;
using System.Text.Json;

namespace ForceQuit.Config;

public class GameWatchList
{
    private static readonly string ConfigDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ForceQuit");

    private static readonly string ConfigPath = Path.Combine(ConfigDir, "watchlist.json");

    public List<string> ExeNames { get; private set; } = new();

    public static GameWatchList Load()
    {
        var list = new GameWatchList();
        try
        {
            if (File.Exists(ConfigPath))
            {
                var json = File.ReadAllText(ConfigPath);
                var names = JsonSerializer.Deserialize<List<string>>(json);
                if (names != null)
                {
                    list.ExeNames = names;
                }
            }
        }
        catch (IOException) { }
        catch (JsonException) { }

        return list;
    }

    public void Save()
    {
        Directory.CreateDirectory(ConfigDir);
        var json = JsonSerializer.Serialize(ExeNames, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }

    public bool Add(string exeName)
    {
        exeName = NormalizeExeName(exeName);
        if (string.IsNullOrWhiteSpace(exeName) || ExeNames.Contains(exeName, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        ExeNames.Add(exeName);
        Save();
        return true;
    }

    public bool Remove(string exeName)
    {
        var removed = ExeNames.RemoveAll(n => string.Equals(n, exeName, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed)
        {
            Save();
        }

        return removed;
    }

    private static string NormalizeExeName(string exeName)
    {
        exeName = exeName.Trim();
        if (exeName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            exeName = exeName[..^4];
        }

        return exeName;
    }
}
