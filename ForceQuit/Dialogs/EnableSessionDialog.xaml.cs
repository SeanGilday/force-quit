using System.Windows;

namespace ForceQuit.Dialogs;

public partial class EnableSessionDialog : Window
{
    public bool Enabled { get; private set; }

    public EnableSessionDialog(string gameName)
    {
        InitializeComponent();
        MessageTextBlock.Text = $"ForceQuit detected \"{gameName}\". Enable a game limit for this session?";
    }

    private void YesButton_Click(object sender, RoutedEventArgs e)
    {
        Enabled = true;
        DialogResult = true;
    }

    private void NoButton_Click(object sender, RoutedEventArgs e)
    {
        Enabled = false;
        DialogResult = false;
    }
}
