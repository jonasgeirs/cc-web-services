
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.Shared.Contracts.Dtos;

namespace Cryptocop.Software.API.Services.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetOrdersAsync(string email);
    Task<OrderDto> CreateNewOrderAsync(string email, OrderInputModel order);
}