using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Interfaces;
using Cryptocop.Software.API.Services.Interfaces;
using Cryptocop.Software.Shared.Contracts.Dtos;

namespace Cryptocop.Software.API.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IShoppingCartRepository _shoppingCartRepository;
    private readonly IQueueService _queueService;

    public OrderService(IOrderRepository orderRepository, IShoppingCartRepository shoppingCartRepository, IQueueService queueService)
    {
        _orderRepository = orderRepository;
        _shoppingCartRepository = shoppingCartRepository;
        _queueService = queueService;
    }
    
    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(string email)
    {
        var orders = await _orderRepository.GetOrdersAsync(email);

        if (orders == null)
        {
            return null;
        }

        return orders;
    }

    public async Task<OrderDto> CreateNewOrderAsync(string email, OrderInputModel order)
    {
        var newOrder = await _orderRepository.CreateNewOrderAsync(email, order);

        if (newOrder == null)
        {
            return null;
        }

        var result = await _shoppingCartRepository.DeleteCartAsync(email);

        if (result == null)
        {
            return null;
        }

        await _queueService.PublishMessageAsync("create-order", newOrder);

        return newOrder;
    }
}