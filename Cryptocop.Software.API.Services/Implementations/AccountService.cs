using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Interfaces;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class AccountService : IAccountService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenRepository _tokenRepository;

    public AccountService(IUserRepository userRepository, ITokenRepository tokenRepository)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
    }

    public async Task<UserDto> CreateUserAsync(RegisterInputModel inputModel)
    {
        var user = await _userRepository.CreateUserAsync(inputModel);

        if (user == null)
        {
            return null;
        }

        return user;
    }

    public async Task<UserDto> AuthenticateUserAsync(LoginInputModel loginInputModel)
    {
        var user = await _userRepository.AuthenticateUserAsync(loginInputModel);

        if (user == null)
        {
            return null;
        }

        return user;
    }

    public async Task LogoutAsync(int tokenId)
    {
        await _tokenRepository.VoidTokenAsync(tokenId);

        return;
    }
}