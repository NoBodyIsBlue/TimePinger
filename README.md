# TimePinger (.NET MAUI)

Beispielhafte .NET-MAUI-Oberfläche mit lokaler Benachrichtigung "Denke Aktiv" für jede Zeitaufnahme.

## Funktionen
- Eingabefeld und Button für Zeitaufnahmen. Jede Bestätigung sendet sofort eine lokale Benachrichtigung mit dem Text "Denke Aktiv" plus der optionalen Notiz.
- Zweites Eingabefeld plus Button für eine temporäre Überbrückung (z. B. 2 Stunden), während der keine Benachrichtigungen ausgelöst werden.
- Ruhezeit von 22:00 bis 04:00 Uhr, in der keine Benachrichtigungen gesendet werden.

## Wichtige Dateien
- `TimePinger/MainPage.xaml` – UI mit zwei Eingabefeldern und den Buttons.
- `TimePinger/MainPage.xaml.cs` – Event-Handler, die Erinnerungen auslösen oder Pausen setzen.
- `TimePinger/Services/ReminderScheduler.cs` – Logik für Ruhezeiten, Pausen und das Versenden lokaler Benachrichtigungen über `Plugin.LocalNotification`.
- `TimePinger/MauiProgram.cs` – Registrierung der Services und Aktivierung von `UseLocalNotification()`.

> Hinweis: Um Benachrichtigungen außerhalb der App zu erhalten, muss die App auf den Zielplattformen mit den jeweiligen Berechtigungen gebaut und das NuGet-Paket `Plugin.LocalNotification` wiederhergestellt werden.
