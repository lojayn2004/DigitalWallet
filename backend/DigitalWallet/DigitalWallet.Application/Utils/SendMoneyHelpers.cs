using DigitalWallet.Application.Common.Dtos.SendMoney;
using DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand;
using System.Xml.Linq;

namespace DigitalWallet.Application.Utils
{
    internal static class SendMoneyHelpers
    {
        public static XElement GetXmlBodyForSendMoneyToBank(SendMoneyCommand command)
        {
            var paymentRequestMessageXml = new XElement("PaymentRequestMessage",
                GetTransferInfo(command),
                GetSenderXml(command.sendDto.SenderAccountId),
                GetReceiverXml(command.sendDto.Receiver)

            );

            if(command.sendDto.Notes.Any())
            {
                var notes = new XElement("Notes");
                paymentRequestMessageXml.Add(notes);


                foreach(var note in command.sendDto.Notes)
                {
                    notes.Add(new XElement("Note", note));
                }
            }

            if(command.sendDto.PaymentType != 99)
            {
             
                paymentRequestMessageXml.Add(new XElement("PaymentType", command.sendDto.PaymentType));
            }

            if(command.sendDto.ChargeDetails.ToLower() != "sha")
            {
                paymentRequestMessageXml.Add(new XElement("ChargeDetails", command.sendDto.ChargeDetails));
            }

            return paymentRequestMessageXml;
        }

        private static XElement GetTransferInfo(SendMoneyCommand command)
        {
            var transferInfoxml = new XElement("TransferInfo",
                new XElement("Reference", Guid.NewGuid()),
                new XElement("Amount", command.sendDto.Price),
                new XElement("Currency", command.sendDto.Currency),
                new XElement("Date", DateTime.UtcNow)


            );

            return transferInfoxml;
        }



        private static XElement GetSenderXml(Guid AccountId)
        {
            var senderXml = new XElement("SenderInfo",
                new XElement("AccountNumber", AccountId)

            );

            return senderXml;
        }

        private static XElement GetReceiverXml(ReceiverAccountInfoDto receiverDto)
        {
            var receiverXml = new XElement("ReceiverInfo",
                new XElement("AccountNumber", receiverDto.AccountId),
                new XElement("BankCode" , receiverDto.BankCode),
                new XElement("BeneficiaryName", receiverDto.BeneficiaryName)

            );

            return receiverXml;

        }
    }
}
