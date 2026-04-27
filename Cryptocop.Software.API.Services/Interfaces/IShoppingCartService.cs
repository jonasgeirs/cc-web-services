using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.InputModels;

namespace Cryptocop.Software.API.Services.Interfaces;

public interface IShoppingCartService
{
    Task<IEnumerable<ShoppingCartItemDto>> GetCartItemsAsync(string email);
    Task<int?> AddCartItemAsync(string email, ShoppingCartItemInputModel shoppingCartItemItem);
    Task<int?> RemoveCartItemAsync(string email, int id);
    Task<int?> UpdateCartItemQuantityAsync(string email, int id, UpdateShoppingCartItemInputModel quantity);
    Task<int?> ClearCartAsync(string email);
}