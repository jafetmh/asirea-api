using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authentication;
        public AuthController(IAuthService authentication)
        {
           _authentication = authentication;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            Response<User> response = await _authentication.AuthenticateUser(request);
            if(!response.Success) return Unauthorized(response);
            return Ok(response);
        }

        [HttpPost]
        [Route("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthRequest request)
        {
            Response<User> response = await _authentication.AuthenticateUserWithGoogle(request);
            if (!response.Success) return Unauthorized(response);
            return Ok(response);

        }

    }
}
