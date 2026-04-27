using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Services.Helpers;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class CryptoCurrencyService : ICryptoCurrencyService
{

    HttpClient _httpClient;

    public CryptoCurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<CryptoCurrencyDto>> GetAvailableCryptocurrenciesAsync()
    {
        var response = await _httpClient.GetAsync("v2/assets");
        response.EnsureSuccessStatusCode();
        var assets = await HttpResponseMessageExtensions.DeserializeJsonToList<CryptoCurrencyDto>(response, true);

        string[] availableCryptocurrencies = { "bitcoin", "ethereum", "tether", "chainlink" };

        var filteredAssets = assets.Where(c => availableCryptocurrencies.Contains(c.Slug)).ToList();

        return filteredAssets;
    }
}