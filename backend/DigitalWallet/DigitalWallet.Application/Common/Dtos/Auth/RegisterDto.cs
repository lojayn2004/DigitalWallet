namespace DigitalWallet.Application.Common.Dtos.Auth
{
    public class RegisterDto
    {
        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string PhoneNumber { get; set; } = default!;


        public string Password { get; set; } = default!;
    }
}
