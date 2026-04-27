using Cryptocop.Software.Shared.Contracts.Dtos;
using Cryptocop.Software.API.Models.Entities;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Contexts;
using Cryptocop.Software.API.Repositories.Helpers;
using Cryptocop.Software.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cryptocop.Software.API.Repositories.Implementations;

public class OrderRepository : IOrderRepository
{
    private readonly CryptoCopDbContext _dbContext;

    public OrderRepository(CryptoCopDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(string email)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var orders = await _dbContext
                        .Orders
                        .Include(o => o.OrderItems)
                        .Where(o => o.UserId == userId)
                        .Select(o => new OrderDto
                        {
                            Id = o.Id,
                            Email = o.Email,
                            FullName = o.FullName,
                            StreetName = o.StreetName,
                            HouseNumber = o.HouseNumber,
                            ZipCode = o.ZipCode,
                            Country = o.Country,
                            City = o.City,
                            CardholderName = o.CardholderName,
                            CreditCard = o.MaskedCreditCard,
                            OrderDate = o.OrderDate.ToString("dd.MM.yyyy"),
                            TotalPrice = o.TotalPrice,
                            OrderItems = o.OrderItems.Select(i => new OrderItemDto
                            {
                                Id = i.Id,
                                ProductIdentifier = i.ProductIdentifier,
                                Quantity = i.Quantity,
                                UnitPrice = i.UnitPrice,
                                TotalPrice = i.TotalPrice
                            }).ToList()
                        }).ToListAsync();

        if (orders.Count() == 0)
        {
            return new List<OrderDto>();
        }

        return orders;
    }

    public async Task<OrderDto> CreateNewOrderAsync(string email, OrderInputModel order)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var address = await _dbContext.Addresses.FirstOrDefaultAsync(a => a.Id == order.AddressId && a.UserId == userId);

        if (address == null)
        {
            return null;
        }

        var paymentCard = await _dbContext.PaymentCards.FirstOrDefaultAsync(p => p.Id == order.PaymentCardId && p.UserId == userId);

        if (paymentCard == null)
        {
            return null;
        }

        var maskedPaymentCardNumber = PaymentCardHelper.MaskPaymentCard(paymentCard.CardNumber);

        var shoppingCart = await _dbContext.ShoppingCarts.Where(s => s.UserId == userId).FirstOrDefaultAsync();

        if (shoppingCart == null)
        {
            return null;
        }

        var shoppingCartItems = await _dbContext.ShoppingCartItems.Where(s => s.ShoppingCartId == shoppingCart.Id).ToListAsync();

        if (shoppingCartItems.Count() == 0)
        {
            return null;
        }

        var newOrder = new Order
        {
            Email = email,
            FullName = user.FullName,
            StreetName = address.StreetName,
            HouseNumber = address.HouseNumber,
            ZipCode = address.ZipCode,
            Country = address.Country,
            City = address.City,
            CardholderName = paymentCard.CardholderName,
            MaskedCreditCard = maskedPaymentCardNumber,
            OrderDate = DateTime.UtcNow,
            TotalPrice = shoppingCartItems.Sum(s => s.UnitPrice * s.Quantity),
            UserId = userId
        };

        await _dbContext.Orders.AddAsync(newOrder);
        await _dbContext.SaveChangesAsync();

        foreach (var shoppingCartItem in shoppingCartItems)
        {
            var newOrderItem = new OrderItem
            {
                ProductIdentifier = shoppingCartItem.ProductIdentifier.ToUpper(),
                Quantity = shoppingCartItem.Quantity,
                UnitPrice = shoppingCartItem.UnitPrice,
                TotalPrice = shoppingCartItem.UnitPrice * shoppingCartItem.Quantity,
                OrderId = newOrder.Id
            };
            await _dbContext.AddAsync(newOrderItem);
        }

        await _dbContext.SaveChangesAsync();

        var OrderItems = await _dbContext.OrderItems.Where(o => o.OrderId == newOrder.Id).ToListAsync();

        if (OrderItems.Count() == 0)
        {
            return null;
        }

        return new OrderDto
        {
            Id = newOrder.Id,
            Email = newOrder.Email,
            FullName = newOrder.FullName,
            StreetName = newOrder.StreetName,
            HouseNumber = newOrder.HouseNumber,
            ZipCode = newOrder.ZipCode,
            Country = newOrder.Country,
            City = newOrder.City,
            CardholderName = newOrder.CardholderName,
            CreditCard = paymentCard.CardNumber,
            OrderDate = newOrder.OrderDate.ToString("dd.MM.yyyy"),
            TotalPrice = newOrder.TotalPrice,
            OrderItems = OrderItems.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductIdentifier = i.ProductIdentifier,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList()
        };
    }
}