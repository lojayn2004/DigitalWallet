namespace DigitalWallet.Application.Common.Dtos.SendMoney
{
    public class SendMoneyDto
    {
        
        public Guid SenderAccountId { get; set; }

        public decimal Price { get; set; }

        public string Currency { get; set; } = default!;


        public ReceiverAccountInfoDto Receiver { get; set; }

        public List<string> Notes { get; set; }


        public int PaymentType { get; set; }

        public string ChargeDetails { get; set; } = default!;




    }
}
