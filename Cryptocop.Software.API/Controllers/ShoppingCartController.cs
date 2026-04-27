using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cryptocop.Software.API.Controllers;

[Authorize]
[Route("api/cart")]
[ApiController]
public class ShoppingCartController : ControllerBase
{
    private readonly IShoppingCartService _shoppingCartService;

    public ShoppingCartController(IShoppingCartService shoppingCartService)
    {
        _shoppingCartService = shoppingCartService;
    }

    [HttpGet]
    [Route("")]
    public async Task<IActionResult> GetCartItemsAsync()
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var shoppingCartItems = await _shoppingCartService.GetCartItemsAsync(email);

            if (shoppingCartItems == null)
            {
                return NotFound("User requesting shopping cart items not found");
            }

            return Ok(shoppingCartItems);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    [Route("")]
    public async Task<IActionResult> AddCartItemAsync([FromBody] ShoppingCartItemInputModel shoppingCartItemItem)
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var result = await _shoppingCartService.AddCartItemAsync(email, shoppingCartItemItem);

            if (result == null)
            {
                return NotFound("Shopping cart item not found");
            }

            //201 Created
            return StatusCode(201, $"Created Shopping cart item with id {result}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> DeleteCartItemAsync(int id)
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var result = await _shoppingCartService.RemoveCartItemAsync(email, id);

            if (result == null)
            {
                return NotFound("Shopping cart item not found");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPatch]
    [Route("{id:int}")]
    public async Task<IActionResult> UpdateCartItemQuantityAsync(int id, [FromBody] UpdateShoppingCartItemInputModel quantity)
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var result = await _shoppingCartService.UpdateCartItemQuantityAsync(email, id, quantity);

            if (result == null)
            {
                return NotFound("Shopping cart item not found");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete]
    [Route("")]
    public async Task<IActionResult> ClearCartAsync()
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var result = await _shoppingCartService.ClearCartAsync(email);

            if (result == null)
            {
                return NotFound("Shopping cart not found");
            }
            
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}