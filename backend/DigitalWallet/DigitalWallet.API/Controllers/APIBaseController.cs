using DigitalWallet.Domain.Result;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Controllers
{
    public class APIBaseController: ControllerBase
    {
        protected IActionResult GetProblemResult(Error error)
        {
           
            var problemDetails = new
            {
                Title = error.Message,
                Code = error.Code,
                Status = (int)error.Type,
               

            };
            
            return new ObjectResult(problemDetails)
            {
                StatusCode = (int)error.Type,
                ContentTypes = { "application/problem+json" }
            };


        }

       
}
}
