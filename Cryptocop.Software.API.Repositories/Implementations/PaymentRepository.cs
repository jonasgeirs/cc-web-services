using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.Entities;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Contexts;
using Cryptocop.Software.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cryptocop.Software.API.Repositories.Implementations;

public class PaymentRepository : IPaymentRepository
{
    private readonly CryptoCopDbContext _dbContext;

    public PaymentRepository(CryptoCopDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<int?> AddPaymentCardAsync(string email, PaymentCardInputModel paymentCard)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var paymentCardEntity = new PaymentCard
        {
            CardholderName = paymentCard.CardholderName,
            CardNumber = paymentCard.CardNumber,
            Month = paymentCard.Month,
            Year = paymentCard.Year,
            UserId = userId
        };

        await _dbContext.PaymentCards.AddAsync(paymentCardEntity);
        await _dbContext.SaveChangesAsync();

        return paymentCardEntity.Id;
    }

    public async Task<IEnumerable<PaymentCardDto>> GetStoredPaymentCardsAsync(string email)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var paymentCards = await _dbContext
                                .PaymentCards
                                .Where(p => p.UserId == userId)
                                .Select(p => new PaymentCardDto
                                {
                                    Id = p.Id,
                                    CardholderName = p.CardholderName,
                                    CardNumber = p.CardNumber,
                                    Month = p.Month,
                                    Year = p.Year,
                                }).ToListAsync();

        if (paymentCards.Count() == 0)
        {
            return new List<PaymentCardDto>();
        }
        
        return paymentCards;
    }
}