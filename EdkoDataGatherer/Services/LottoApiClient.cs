namespace EdkoDataGatherer.Services;

using EdkoDataGatherer.Models;
using System.Net.Http.Headers;
using System.Text.Json;

public class LottoApiClient
{
    private const string ApiUrl =
        "https://developers.lotto.pl/api/open/v1/lotteries/info/game-jackpot";

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public LottoApiClient(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
    }

    public async Task<JackpotResponse> GetJackpotAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{ApiUrl}?gameType=EuroJackpot");

        request.Headers.Add("secret", _apiKey);
        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"LOTTO API returned {(int)response.StatusCode}: " +
                content[..Math.Min(content.Length, 500)]);
        }

        var result = JsonSerializer.Deserialize<JackpotResponse>(
            content,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (result == null || result.JackpotValue <= 0)
        {
            throw new InvalidOperationException(
                $"Invalid jackpot response: {content}");
        }

        return result;
    }
}
