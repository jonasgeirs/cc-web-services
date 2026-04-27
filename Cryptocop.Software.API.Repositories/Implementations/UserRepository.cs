using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.Entities;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Contexts;
using Cryptocop.Software.API.Repositories.Helpers;
using Cryptocop.Software.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cryptocop.Software.API.Repositories.Implementations;

public class UserRepository : IUserRepository
{
    private readonly CryptoCopDbContext _dbContext;
    private readonly ITokenRepository _tokenRepository;

    public UserRepository(CryptoCopDbContext dbContext, ITokenRepository tokenRepository)
    {
        _dbContext = dbContext;
        _tokenRepository = tokenRepository;
    }

    public async Task<UserDto> CreateUserAsync(RegisterInputModel inputModel)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == inputModel.Email);

        if (user != null)
        {
            return null;
        }

        var hashedPassword = HashingHelper.HashPassword(inputModel.Password);

        var newUser = new User
        {
            FullName = inputModel.FullName,
            Email = inputModel.Email,
            HashedPassword = hashedPassword,
        };

        await _dbContext.Users.AddAsync(newUser);
        await _dbContext.SaveChangesAsync();

        var tokenId = await _tokenRepository.CreateNewTokenAsync();

        return new UserDto
        {
            Id = newUser.Id,
            FullName = newUser.FullName,
            Email = newUser.Email,
            TokenId = tokenId.Id,
        };
    }

    public async Task<UserDto> AuthenticateUserAsync(LoginInputModel loginInputModel)
    {
        var hashedPassword = HashingHelper.HashPassword(loginInputModel.Password);
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginInputModel.Email && u.HashedPassword == hashedPassword);

        if (user == null)
        {
            return null;
        }

        var tokenId = await _tokenRepository.CreateNewTokenAsync();

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            TokenId = tokenId.Id,
        };
    }
}