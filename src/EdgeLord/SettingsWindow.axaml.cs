using Avalonia.Controls;
using Avalonia.Interactivity;

namespace EdgeLord;

public partial class SettingsWindow : Window
{
    // For the designer only.
    public SettingsWindow() => InitializeComponent();

    internal SettingsWindow(Settings settings) : this()
    {
        // Not in settings.json; the Startup shortcut is the setting, so apply it right away.
        StartWithWindowsBox.IsChecked = StartWithWindows.IsOn;
        StartWithWindowsBox.IsCheckedChanged += (_, _) =>
        {
            try { StartWithWindows.Set(StartWithWindowsBox.IsChecked == true); }
            catch (Exception ex) { Log.Write($"Couldn't change Start with Windows: {ex.Message}"); }
            StartWithWindowsBox.IsChecked = StartWithWindows.IsOn;
        };
        CloseEdge.IsChecked = settings.CloseEdge;
        AskAfterCloses.Value = settings.AskAfterCloses;
        AskWithinMinutes.Value = settings.AskWithinMinutes;
        AutoUpdate.IsChecked = settings.AutoUpdate;
        UpdateEveryHours.Value = Math.Max(1, settings.UpdateEveryHours);
        VersionText.Text = $"You have version {App.AppVersion}. Updates install once this window is closed and edge Lord restarts itself; to check now, use the tray menu.";
        Closed += (_, _) =>
        {
            settings.AutoUpdate = AutoUpdate.IsChecked == true;
            settings.UpdateEveryHours = (int)(UpdateEveryHours.Value ?? settings.UpdateEveryHours);
            settings.CloseEdge = CloseEdge.IsChecked == true;
            settings.AskAfterCloses = (int)(AskAfterCloses.Value ?? settings.AskAfterCloses);
            settings.AskWithinMinutes = (int)(AskWithinMinutes.Value ?? settings.AskWithinMinutes);
            settings.Save();
        };
    }

    private void CloseClicked(object? sender, RoutedEventArgs e) => Close();
}
