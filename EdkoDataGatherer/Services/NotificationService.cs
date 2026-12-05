namespace EdkoDataGatherer.Services;

using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using System.Globalization;

public class NotificationService
{

    public void ShowJackpotNotification(
        decimal amount,
        DateTimeOffset? nextDraw)
    {
        var formattedAmount = amount.ToString(
            "N0",
            CultureInfo.GetCultureInfo("pl-PL"));

        var drawText = nextDraw.HasValue
            ? nextDraw.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm")
            : "Unknown";

        var notification = new AppNotificationBuilder()
            .AddText("🎰 EuroJackpot")
            .AddText($"💰 Jackpot: {formattedAmount} zł")
            .AddText($"📅 Next draw: {drawText} | Updated: {DateTime.Now:HH:mm}")
            .BuildNotification();

        AppNotificationManager.Default.Show(notification);
    }


    public void ShowErrorNotification(string error)
    {
        var notification = new AppNotificationBuilder()
            .AddText("⚠️ EuroJackpot Monitor")
            .AddText("Unable to retrieve jackpot information.")
            .AddText(error)
            .BuildNotification();

        AppNotificationManager.Default.Show(notification);
    }
}
