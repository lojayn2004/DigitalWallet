namespace DigitalWallet.API.Dtos.BankAccount
{
    public class BankAccountDto
    {
        public Guid UserId { get; set; }

        public Guid BankId { get; set; }

        public decimal InitialBalanace { get; set; }

        public string Currency { get; set; } = "EGY";
    }
}
