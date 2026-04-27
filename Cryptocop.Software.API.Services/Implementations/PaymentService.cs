using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Interfaces;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }
    
    public async Task<int?> AddPaymentCardAsync(string email, PaymentCardInputModel paymentCard)
    {
        var result = await _paymentRepository.AddPaymentCardAsync(email, paymentCard);

        if (result == null)
        {
            return null;
        }

        return result;
    }

    public async Task<IEnumerable<PaymentCardDto>> GetStoredPaymentCardsAsync(string email)
    {
        var paymentCards = await _paymentRepository.GetStoredPaymentCardsAsync(email);

        if (paymentCards == null)
        {
            return null;
        }

        return paymentCards;
    }
}