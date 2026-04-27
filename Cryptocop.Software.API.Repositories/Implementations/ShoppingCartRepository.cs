using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.Entities;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Contexts;
using Cryptocop.Software.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cryptocop.Software.API.Repositories.Implementations;

public class ShoppingCartRepository : IShoppingCartRepository
{
    private readonly CryptoCopDbContext _dbContext;

    public ShoppingCartRepository(CryptoCopDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<ShoppingCartItemDto>> GetCartItemsAsync(string email)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var shoppingCart = await _dbContext.ShoppingCarts.FirstOrDefaultAsync(s => s.UserId == userId);

        if (shoppingCart == null)
        {
            shoppingCart = new ShoppingCart
            {
                UserId = userId
            };

            await _dbContext.ShoppingCarts.AddAsync(shoppingCart);
            await _dbContext.SaveChangesAsync();
        }

        var shoppingCartItems = await _dbContext
                                .ShoppingCartItems
                                .Where(s => s.ShoppingCartId == shoppingCart.Id)
                                .Select(s => new ShoppingCartItemDto
                                {
                                    Id = s.Id,
                                    ProductIdentifier = s.ProductIdentifier,
                                    Quantity = s.Quantity,
                                    UnitPrice = s.UnitPrice,
                                }).ToListAsync();

        if (shoppingCartItems.Count() == 0)
        {
            return new List<ShoppingCartItemDto>();
        }

        return shoppingCartItems;
    }

    public async Task<int?> AddCartItemAsync(string email, ShoppingCartItemInputModel shoppingCartItemItem, float priceInUsd)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            throw new Exception("User not found");
        }

        var userId = user.Id;

        var shoppingCart = await _dbContext.ShoppingCarts.FirstOrDefaultAsync(s => s.UserId == userId);

        if (shoppingCart == null)
        {
            shoppingCart = new ShoppingCart
            {
                UserId = userId
            };

            await _dbContext.ShoppingCarts.AddAsync(shoppingCart);
            await _dbContext.SaveChangesAsync();
        }

        if (shoppingCartItemItem.Quantity == null)
        {
            throw new Exception("Quantity not found");
        }

        var shoppingCartItem = await _dbContext.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductIdentifier == shoppingCartItemItem.ProductIdentifier && s.ShoppingCartId == shoppingCart.Id);

        //Original implementation
        //if (shoppingCartItem != null)
        //{
        //    shoppingCartItem.Quantity += shoppingCartItemItem.Quantity.Value;
        //    
        //    await _dbContext.SaveChangesAsync();
        //    
        //    return shoppingCartItem.Id;
        //}

        var newShoppingCartItem = new ShoppingCartItem
        {
            ProductIdentifier = shoppingCartItemItem.ProductIdentifier.ToUpper(),
            Quantity = shoppingCartItemItem.Quantity.Value,
            UnitPrice = priceInUsd,
            ShoppingCartId = shoppingCart.Id
        };

        await _dbContext.ShoppingCartItems.AddAsync(newShoppingCartItem);
        await _dbContext.SaveChangesAsync();

        return newShoppingCartItem.Id;
    }

    public async Task<int?> RemoveCartItemAsync(string email, int id)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var shoppingCart = await _dbContext.ShoppingCarts.FirstOrDefaultAsync(s => s.UserId == userId);

        if (shoppingCart == null)
        {
            return null;
        }

        var shoppingCartItem = await _dbContext.ShoppingCartItems.FirstOrDefaultAsync(i => i.Id == id && i.ShoppingCartId == shoppingCart.Id);

        if (shoppingCartItem == null)
        {
            return null;
        }

        _dbContext.ShoppingCartItems.Remove(shoppingCartItem);
        await _dbContext.SaveChangesAsync();

        return shoppingCartItem.Id;
    }

    public async Task<int?> UpdateCartItemQuantityAsync(string email, int id, UpdateShoppingCartItemInputModel quantity)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var shoppingCart = await _dbContext.ShoppingCarts.FirstOrDefaultAsync(s => s.UserId == userId);

        if (shoppingCart == null)
        {
            return null;
        }

        var shoppingCartItem = await _dbContext.ShoppingCartItems.FirstOrDefaultAsync(i => i.Id == id && i.ShoppingCartId == shoppingCart.Id);

        if (shoppingCartItem == null)
        {
            return null;
        }

        if (quantity.Quantity == null)
        {
            return null;
        }

        shoppingCartItem.Quantity = quantity.Quantity.Value;

        await _dbContext.SaveChangesAsync();

        return shoppingCartItem.Id;
    }

    public async Task<int?> ClearCartAsync(string email)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var shoppingCart = await _dbContext.ShoppingCarts.FirstOrDefaultAsync(s => s.UserId == userId);

        if (shoppingCart == null)
        {
            return null;
        }

        var shoppingCartItems = await _dbContext.ShoppingCartItems.Where(s => s.ShoppingCartId == shoppingCart.Id).ToListAsync();

        if (shoppingCartItems.Count() == 0)
        {
            //Cart already cleared
            return shoppingCart.Id;
        }

        foreach (var shoppingCartItem in shoppingCartItems)
        {
            _dbContext.ShoppingCartItems.Remove(shoppingCartItem);
        }

        await _dbContext.SaveChangesAsync();

        return shoppingCart.Id;
    }

    public async Task<int?> DeleteCartAsync(string email)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var shoppingCart = await _dbContext.ShoppingCarts.FirstOrDefaultAsync(s => s.UserId == userId);

        if (shoppingCart == null)
        {
            return null;
        }

        _dbContext.ShoppingCarts.Remove(shoppingCart);
        await _dbContext.SaveChangesAsync();

        return shoppingCart.Id;
    }
}