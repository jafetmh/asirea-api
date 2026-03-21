using asirea_api.Models.General;
using asirea_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using asirea_api.IServices;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost]
        [Route("sign-up")]
        public async Task<IActionResult> SingUp([FromBody] User user)
        {
            Response<User> response = await _userService.CreateUser_Async(user);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }
    }
}
