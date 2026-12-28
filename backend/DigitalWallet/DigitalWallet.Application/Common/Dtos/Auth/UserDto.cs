
namespace DigitalWallet.Application.Common.Dtos.Auth
{
     
    public class UserDto
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = default!;

        public string PhoneNumber { get; set; } = default!;

        public string Name { get; set; } = default!;
    }
}
