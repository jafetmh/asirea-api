using System.Security;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.General;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthentication _authentication;
        public AuthController(IAuthentication authentication)
        {
           _authentication = authentication;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            Response<User> response = await _authentication.AuthenticateUser(user);
            if(!response.Success) return StatusCode(500, new { message  = response.Message });
            return Ok(new { User = response.Data, Token = response.Token! });
        }

        [HttpPost]
        [Route("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthRequest request)
        {
            Response<User> response = await _authentication.AuthenticateUserWithGoogle(request.Token);
            if (!response.Success) return StatusCode(500, new { message = response.Message });
            return Ok(new { User = response.Data, Token = response.Token! });

        }

    }
}
