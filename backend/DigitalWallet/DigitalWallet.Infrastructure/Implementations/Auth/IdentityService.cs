using DigitalWallet.Application.Common.Dtos.Auth;
using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using DigitalWallet.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace DigitalWallet.Infrastructure.Implementations.Auth
{
    internal class IdentityService(UserManager<ApplicationUser> _userManager,
       IJwtUtils _jwtUtils) : IIdentityService
    {
        public async Task<Result<UserDto>> CreateUserAsync(RegisterDto register)
        {
            var appUser = new ApplicationUser()
            {
                UserName = register.Name,
                Name = register.Name,
                PhoneNumber = register.PhoneNumber,
                Email = register.Email
            };
            var result = await _userManager.CreateAsync(appUser, register.Password);
            if (!result.Succeeded)
            {
                var message = string.Join(" ", result.Errors.Select(error => error.Description));
                Console.WriteLine($"errors: {message}");
                return Result<UserDto>.Failure(ValidationErrors.Falied);
            }

            var roleResult = await _userManager.AddToRoleAsync(appUser, "User");
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(appUser);
               
                return Result<UserDto>.Failure(ValidationErrors.Falied);
            }

            return Result<UserDto>.Success(new UserDto
            {
                Id = appUser.Id,
                Email = appUser.Email,
                PhoneNumber = appUser.PhoneNumber,
                Name = appUser.Name

            });
        }

        public async Task<bool> EmailExistsAsync(string Email)
        {
            return (await _userManager.FindByEmailAsync(Email)) is not null;
        }

        public async Task<UserDto?> FindUserByEmailAsync(string Email)
        {
            var appUser = await _userManager.FindByEmailAsync(Email);
            if (appUser == null)
                return null;

            return new UserDto
            {
                Id = appUser.Id,
                Email = appUser.Email,
                PhoneNumber = appUser.PhoneNumber,
                Name = appUser.Name
                
            };
        }


        public async Task<UserDto?> FindByIdAsync(Guid UserId)
        {
            var appUser = await _userManager.FindByIdAsync(UserId.ToString());
            if (appUser == null)
                return null;

            return new UserDto
            {
                Id = appUser.Id,
                Email = appUser.Email,
                PhoneNumber = appUser.PhoneNumber,
                Name = appUser.Name

            };
        }

        public async Task<bool> ValidateCredentialsAsync(string Email, string Password)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null)
                return false;

            return await _userManager.CheckPasswordAsync(user, Password);
        }

        public async Task<Result<AuthResponse>> GetAuthResponseAsync(string Email)
        {
            var appUser = await _userManager.FindByEmailAsync(Email);
            if (appUser == null)
                return Result<AuthResponse>.Failure(AuthErrors.InValidCredentials);
            var authResponse = new AuthResponse();
            authResponse.Token = await _jwtUtils.GenerateJwtTokenAsync(appUser.Id);

            return Result<AuthResponse>.Success(authResponse);
        }



    }
}
