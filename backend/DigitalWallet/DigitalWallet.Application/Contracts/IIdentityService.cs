using DigitalWallet.Application.Common.Dtos.Auth;
using DigitalWallet.Domain.Result;

namespace DigitalWallet.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<UserDto>> CreateUserAsync(RegisterDto register);

        Task<UserDto?> FindByIdAsync(Guid UserId);

        Task<Result<AuthResponse>> GetAuthResponseAsync(string Email);

        Task<UserDto?> FindUserByEmailAsync(string Email);

        Task<bool> ValidateCredentialsAsync(string Email, string Password);

        Task<bool> EmailExistsAsync(string Email);

    }
}
