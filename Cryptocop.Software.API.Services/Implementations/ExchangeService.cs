using Cryptocop.Software.API.Models;
using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Services.Helpers;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class ExchangeService : IExchangeService
{
    HttpClient _httpClient;
    public ExchangeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<Envelope<ExchangeDto>> GetExchangesAsync(int pageNumber)
    {
        var response = await _httpClient.GetAsync($"v1/markets?page={pageNumber}");
        response.EnsureSuccessStatusCode();
        var exchanges = await HttpResponseMessageExtensions.DeserializeJsonToList<ExchangeDto>(response, true);

        return new Envelope<ExchangeDto>
        {
            PageNumber = pageNumber,
            Items = exchanges
        };
    }
}