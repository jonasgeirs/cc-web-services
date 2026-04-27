using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cryptocop.Software.API.Controllers;

[Authorize]
[Route("api/orders")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [Route("")]
    public async Task<IActionResult> GetOrdersAsync()
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var orders = await _orderService.GetOrdersAsync(email);

            if (orders == null)
            {
                return NotFound("User requesting orders not found");
            }
            
            return Ok(orders);

        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    [Route("")]
    public async Task<IActionResult> CreateNewOrderAsync([FromBody] OrderInputModel order)
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var newOrder = await _orderService.CreateNewOrderAsync(email, order);

            if (newOrder == null)
            {
                return NotFound("Order not found");
            }

            //201 Created
            return StatusCode(201, $"Order created with id {newOrder.Id}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}