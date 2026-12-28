using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Infrastructure.Options
{
    public class JwtOptions
    {
        [Required]
        [MinLength(32)]
        public string SecretKey { get; set; } = string.Empty;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Required]
        public int ExpiryMinutes { get; set; }
    }
}
