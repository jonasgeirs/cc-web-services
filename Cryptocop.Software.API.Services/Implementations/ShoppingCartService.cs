using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Interfaces;
using Cryptocop.Software.API.Services.Helpers;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class ShoppingCartService : IShoppingCartService
{
    private readonly IShoppingCartRepository _shoppingCartRepository;
    private readonly HttpClient _httpClient;

    public ShoppingCartService(IShoppingCartRepository shoppingCartRepository, HttpClient httpClient)
    {
        _shoppingCartRepository = shoppingCartRepository;
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ShoppingCartItemDto>> GetCartItemsAsync(string email)
    {
        var shoppingCartItems = await _shoppingCartRepository.GetCartItemsAsync(email);

        if (shoppingCartItems == null)
        {
            return null;
        }

        return shoppingCartItems;
    }

    public async Task<int?> AddCartItemAsync(string email, ShoppingCartItemInputModel shoppingCartItemItem)
    {
        var productIdentifier = shoppingCartItemItem.ProductIdentifier;
        var response = await _httpClient.GetAsync($"v1/assets/{productIdentifier}/metrics/market-data");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var asset = await HttpResponseMessageExtensions.DeserializeJsonToObject<CryptoCurrencyDto>(response, true);

        if (asset == null)
        {
            return null;
        }

        float assetPrice = asset.PriceInUsd;

        if (assetPrice == 0.0f)
        {
            return null;
        }

        var result = await _shoppingCartRepository.AddCartItemAsync(email, shoppingCartItemItem, assetPrice);

        if (result == null)
        {
            return null;
        }
    
        return result;
    }

    public async Task<int?> RemoveCartItemAsync(string email, int id)
    {
        var result = await _shoppingCartRepository.RemoveCartItemAsync(email, id);

        if (result == null)
        {
            return null;
        }

        return result;
    }

    public async Task<int?> UpdateCartItemQuantityAsync(string email, int id, UpdateShoppingCartItemInputModel quantity)
    {
        var result = await _shoppingCartRepository.UpdateCartItemQuantityAsync(email, id, quantity);

        if (result == null)
        {
            return null;
        }

        return result;
    }

    public async Task<int?> ClearCartAsync(string email)
    {
        var result = await _shoppingCartRepository.ClearCartAsync(email);

        if (result == null)
        {
            return null;
        }

        return result;
    }
}