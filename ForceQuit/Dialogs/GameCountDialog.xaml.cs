using System.Windows;
using System.Windows.Input;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace ForceQuit.Dialogs;

public partial class GameCountDialog : Window
{
    public int GameCount { get; private set; }

    public GameCountDialog()
    {
        InitializeComponent();
        Loaded += (_, _) => CountTextBox.Focus();
    }

    private void CountTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            TryAccept();
        }
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        TryAccept();
    }

    private void TryAccept()
    {
        if (int.TryParse(CountTextBox.Text, out var count) && count > 0)
        {
            GameCount = count;
            DialogResult = true;
        }
        else
        {
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}
