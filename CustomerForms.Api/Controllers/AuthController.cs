using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using CustomerForms.Core.Interfaces.Managers;
using CustomerForms.Core.Models;
using CustomerForms.Core.Utilities;

namespace CustomerForms.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAccountManager accountManager;
        public AuthController(IAccountManager accountManager)
        {
            this.accountManager = accountManager;
        }


        [HttpGet("GetLoginCode/{userEmail}")]
        public async Task<IActionResult> Get(string userEmail)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await accountManager.GetLoginCodeNew(userEmail),
                Message = "Login Code sent Succesfuly"

            });
        }

        [HttpPost("ValidateLoginCode/{token}")]
        public async Task<IActionResult> LoginWithCode(string token)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await accountManager.LoginWithCode(token)
            });
        }
    }
}
