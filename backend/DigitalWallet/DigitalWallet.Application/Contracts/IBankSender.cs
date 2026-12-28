using System.Xml.Linq;

namespace DigitalWallet.Application.Contracts
{
    public interface IBankSender
    {
        Task<bool> SendMoney(XElement sendMoneyData);

        Task<decimal> GetBalance(Guid AccountId);
    }
}
