using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cryptocop.Software.API.Controllers;

[Authorize]
[Route("api/payments")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<IActionResult> AddPaymentCardAsync([FromBody] PaymentCardInputModel paymentCard)
    {
        var email = User.FindFirst("Email")?.Value ?? "";

        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var result = await _paymentService.AddPaymentCardAsync(email, paymentCard);

        if (result == null)
        {
            return NotFound("User creating payment card not found");
        }
    
        //201 Created
        return StatusCode(201, $"Created payment card with id {result}");
    }

    [HttpGet]
    public async Task<IActionResult> GetStoredPaymentCardsAsync()
    {
        var email = User.FindFirst("Email")?.Value ?? "";

        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var paymentCards = await _paymentService.GetStoredPaymentCardsAsync(email);

        if (paymentCards == null)
        {
            return NotFound("User requesting payment cards not found");
        }

        return Ok(paymentCards);
    }
}