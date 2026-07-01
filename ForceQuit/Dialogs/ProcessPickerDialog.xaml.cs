using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace ForceQuit.Dialogs;

public partial class ProcessPickerDialog : Window
{
    public string? SelectedProcessName { get; private set; }
    public int? SelectedProcessId { get; private set; }

    public ProcessPickerDialog()
    {
        InitializeComponent();
        LoadProcesses();
    }

    private void LoadProcesses()
    {
        var entries = new List<ProcessEntry>();

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (process.MainWindowHandle != IntPtr.Zero
                    && !string.IsNullOrWhiteSpace(process.MainWindowTitle)
                    && !string.Equals(process.ProcessName, "ForceQuit", StringComparison.OrdinalIgnoreCase))
                {
                    entries.Add(new ProcessEntry(process.Id, process.ProcessName, process.MainWindowTitle));
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Process exited or access denied while reading its properties.
            }
            catch (InvalidOperationException)
            {
                // Process exited while reading its properties.
            }
            finally
            {
                process.Dispose();
            }
        }

        ProcessListBox.ItemsSource = entries.OrderBy(e => e.ProcessName).ToList();
    }

    private void ProcessListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        StartButton.IsEnabled = ProcessListBox.SelectedItem is ProcessEntry;
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadProcesses();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        Accept();
    }

    private void ProcessListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ProcessListBox.SelectedItem is ProcessEntry)
        {
            Accept();
        }
    }

    private void Accept()
    {
        if (ProcessListBox.SelectedItem is not ProcessEntry entry)
        {
            return;
        }

        SelectedProcessName = entry.ProcessName;
        SelectedProcessId = entry.Pid;
        DialogResult = true;
    }

    private record ProcessEntry(int Pid, string ProcessName, string WindowTitle)
    {
        public string Display => $"{ProcessName} — {WindowTitle}";
    }
}
