using DigitalWallet.Application.Common.Dtos.SendMoney;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("send")]
    public class SendMoneyController
    {
        [HttpPost]
        public Task<IActionResult> Send(SendMoneyDto sendDto)
        {
            throw new NotImplementedException();
        }
    }
}
