namespace DigitalWallet.Application.Common.Dtos.SendMoney
{
    public class ReceiverAccountInfoDto
    {
        public Guid AccountId { get; set; }

        public string BeneficiaryName { get; set; } = default!;

        public string BankCode { get; set; } = default!;

    }
}
