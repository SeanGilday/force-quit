using System.Windows.Forms;
using ForceQuit.Config;
using Application = System.Windows.Application;

namespace ForceQuit;

public class TrayIconManager : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly GameWatchList _watchList;

    public TrayIconManager(GameWatchList watchList, Action onStartSessionManually)
    {
        _watchList = watchList;

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Start Session Manually...", null, (_, _) => onStartSessionManually());
        contextMenu.Items.Add("Manage Watched Games", null, (_, _) => OpenWatchListEditor());
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add("Exit", null, (_, _) => Application.Current.Shutdown());

        _notifyIcon = new NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Shield,
            Visible = true,
            Text = "ForceQuit",
            ContextMenuStrip = contextMenu
        };

        _notifyIcon.DoubleClick += (_, _) => OpenWatchListEditor();
    }

    private void OpenWatchListEditor()
    {
        var editor = new GameWatchListEditorWindow(_watchList);
        editor.Show();
        editor.Activate();
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
