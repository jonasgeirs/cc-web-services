using System.Diagnostics.Eventing.Reader;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cryptocop.Software.API.Controllers;

[Authorize]
[Route("api/addresses")]
[ApiController]
public class AddressController : ControllerBase
{
    private readonly IAddressService _addressService;

    public AddressController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpGet]
    [Route("")]
    public async Task<IActionResult> GetAllAddressesAsync()
    {
        try
        {
            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var addresses = await _addressService.GetAllAddressesAsync(email);

            if (addresses == null)
            {
                return NotFound("User requesting addresses not found");
            }

            return Ok(addresses);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    [Route("")]
    public async Task<IActionResult> AddAddressAsync([FromBody] AddressInputModel address)
    {
        var email = User.FindFirst("Email")?.Value ?? "";

        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var result = await _addressService.AddAddressAsync(email, address);

        if (result == null)
        {
            return NotFound("User creating address not found");
        }

        //201 Created
        return StatusCode(201, $"Created address with id {result}"); 
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> DeleteAddressAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                throw new IndexOutOfRangeException("Address id must be greater than 0");
            }

            var email = User.FindFirst("Email")?.Value ?? "";

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            var result = await _addressService.DeleteAddressAsync(email, id);

            if (result == null)
            {
                return NotFound("Address or user not found");
            }

            //204 No Content
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}