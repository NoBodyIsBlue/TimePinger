using Microsoft.Maui.Controls;
using TimePinger.Services;

namespace TimePinger;

public partial class MainPage : ContentPage
{
    private readonly ReminderScheduler _reminderScheduler;

    public MainPage(ReminderScheduler reminderScheduler)
    {
        InitializeComponent();
        _reminderScheduler = reminderScheduler;
    }

    public MainPage() : this(new ReminderScheduler())
    {
        // Parameterless constructor for XAML previewers.
    }

    private async void OnConfirmLogClicked(object sender, EventArgs e)
    {
        var note = string.IsNullOrWhiteSpace(LogEntry.Text)
            ? "Zeitaufnahme"
            : LogEntry.Text.Trim();

        var result = await _reminderScheduler.TrySendReminderAsync(note);
        StatusLabel.Text = result;
    }

    private void OnStartPauseClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(PauseEntry.Text, out var hours) || hours <= 0)
        {
            StatusLabel.Text = "Bitte eine gültige Stundenzahl eingeben.";
            return;
        }

        _reminderScheduler.StartPause(TimeSpan.FromHours(hours));
        StatusLabel.Text = $"Überbrückung aktiv bis {_reminderScheduler.PauseUntil?.LocalDateTime:HH:mm}.";
    }
}
