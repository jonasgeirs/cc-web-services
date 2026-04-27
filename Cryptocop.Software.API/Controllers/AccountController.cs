using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cryptocop.Software.API.Controllers;

[Route("api/account")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;
    private readonly ITokenService _tokenService;

    public AccountController(IAccountService accountService, ITokenService tokenService)
    {
        _accountService = accountService;
        _tokenService = tokenService;
    }

    //Unauthorized
    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterInputModel inputModel)
    {
        try
        {
            var user = await _accountService.CreateUserAsync(inputModel);

            if (user == null)
            {
                return Conflict("User already exists");
            }

            var token = await _tokenService.GenerateJwtTokenAsync(user);

            return Ok(token);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Unauthorized
    [HttpPost]
    [Route("signin")]
    public async Task<IActionResult> SignInAsync([FromBody] LoginInputModel inputModel)
    {
        try
        {
            var user = await _accountService.AuthenticateUserAsync(inputModel);

            if (user == null)
            {
                return Unauthorized("Authentication failed");
            }

            var token = await _tokenService.GenerateJwtTokenAsync(user);

            return Ok(token);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [Authorize]
    [HttpGet("signout")]
    public async Task<IActionResult> SignOutAsync()
    {
        try
        {
            var tokenId = int.Parse(User.FindFirst("TokenId")?.Value ?? "0");

            if (tokenId == 0)
            {
                return Unauthorized("TokenId not found");
            }

            await _accountService.LogoutAsync(tokenId);

            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}