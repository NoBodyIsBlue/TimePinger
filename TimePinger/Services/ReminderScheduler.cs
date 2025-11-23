using Plugin.LocalNotification;

namespace TimePinger.Services;

public class ReminderScheduler
{
    private readonly LocalNotificationCenter _notificationCenter = LocalNotificationCenter.Current;
    private DateTimeOffset? _pauseUntil;
    private readonly TimeSpan _quietStart = new(22, 0, 0);
    private readonly TimeSpan _quietEnd = new(4, 0, 0);

    public DateTimeOffset? PauseUntil => _pauseUntil;

    public void StartPause(TimeSpan duration)
    {
        _pauseUntil = DateTimeOffset.Now.Add(duration);
    }

    public async Task<string> TrySendReminderAsync(string note)
    {
        var now = DateTimeOffset.Now;

        if (IsInQuietHours(now))
        {
            return "Keine Erinnerung während der Ruhezeit (22–04 Uhr).";
        }

        if (_pauseUntil.HasValue && now < _pauseUntil.Value)
        {
            var remaining = _pauseUntil.Value - now;
            return $"Überbrückung aktiv für {remaining:hh\\:mm}.";
        }

        await SendNotificationAsync(note);
        return "Erinnerung gesendet: Denke Aktiv.";
    }

    private bool IsInQuietHours(DateTimeOffset now)
    {
        var localTime = now.LocalDateTime.TimeOfDay;
        return localTime >= _quietStart || localTime < _quietEnd;
    }

    private Task SendNotificationAsync(string note)
    {
        var notification = new LocalNotificationRequest
        {
            Title = "Denke Aktiv",
            Description = string.IsNullOrWhiteSpace(note) ? "Zeitaufnahme" : note,
            NotificationId = (int)DateTimeOffset.Now.ToUnixTimeSeconds()
        };

        return _notificationCenter.Show(request: notification);
    }
}
