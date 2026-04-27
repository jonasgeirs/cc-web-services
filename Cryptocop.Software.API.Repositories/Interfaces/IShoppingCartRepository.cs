using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.InputModels;

namespace Cryptocop.Software.API.Repositories.Interfaces;

public interface IShoppingCartRepository
{
    Task<IEnumerable<ShoppingCartItemDto>> GetCartItemsAsync(string email);
    Task<int?> AddCartItemAsync(string email, ShoppingCartItemInputModel shoppingCartItemItem, float priceInUsd);
    Task<int?> RemoveCartItemAsync(string email, int id);
    Task<int?> UpdateCartItemQuantityAsync(string email, int id, UpdateShoppingCartItemInputModel quantity);
    Task<int?> ClearCartAsync(string email);
    Task<int?> DeleteCartAsync(string email);
}