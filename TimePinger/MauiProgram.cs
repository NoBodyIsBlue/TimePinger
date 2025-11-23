using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Plugin.LocalNotification;
using TimePinger.Services;

namespace TimePinger;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLocalNotification();

        builder.Services.AddSingleton<ReminderScheduler>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
