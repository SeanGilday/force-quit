using System.Windows;
using System.Windows.Input;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace ForceQuit.Config;

public partial class GameWatchListEditorWindow : Window
{
    private readonly GameWatchList _watchList;

    public GameWatchListEditorWindow(GameWatchList watchList)
    {
        InitializeComponent();
        _watchList = watchList;
        RefreshList();
    }

    private void RefreshList()
    {
        ExeListBox.ItemsSource = null;
        ExeListBox.ItemsSource = _watchList.ExeNames.OrderBy(n => n).ToList();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        AddFromTextBox();
    }

    private void ExeNameTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddFromTextBox();
        }
    }

    private void AddFromTextBox()
    {
        var name = ExeNameTextBox.Text;
        if (_watchList.Add(name))
        {
            ExeNameTextBox.Clear();
            RefreshList();
        }
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (ExeListBox.SelectedItem is string selected)
        {
            _watchList.Remove(selected);
            RefreshList();
        }
    }
}
