using DigitalWallet.Application.Contracts;
using System.Xml.Linq;

namespace DigitalWallet.Infrastructure.Implementations.BankSender
{
    // Implemnted when we have a real bank
    internal class BankSender : IBankSender
    {
        public async  Task<bool> SendMoney(XElement sendMoneyData)
        {
            //  calling the bank api



            return true;
        }


        public async Task<decimal> GetBalance(Guid AccountId)
        {
            // call bank api to get this account balance 
            // might need extra layers of security
            return 100000.89m;
        }
    }
}
