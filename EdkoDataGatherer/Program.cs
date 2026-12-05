using EdkoDataGatherer.Services;
using Microsoft.Windows.AppNotifications;

var apiKey = "";


if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("ERROR: LOTTO_API_KEY is missing.");
    Environment.ExitCode = 1;
    return;
}

var notificationService = new NotificationService();

// Register the application with Windows
AppNotificationManager.Default.Register();

using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(30)
};

var lottoClient = new LottoApiClient(httpClient, apiKey);

try
{
    Console.WriteLine("Fetching EuroJackpot...");

    var jackpot = await lottoClient.GetJackpotAsync();

    Console.WriteLine($"Jackpot: {jackpot.JackpotValue:N0} zł");

    notificationService.ShowJackpotNotification(
        jackpot.JackpotValue,
        jackpot.ClosestDraw);

    Console.WriteLine("Notification sent successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR: {ex}");

    notificationService.ShowErrorNotification(
        "Check application logs for details.");

    Environment.ExitCode = 1;
}
