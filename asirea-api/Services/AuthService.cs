using System.Security;
using asirea_api.General;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IAuthenticationToken _authenticationToken;
        public AuthService(IUserService userService, IAuthenticationToken authenticationToken) { 
            _userService = userService;
            _authenticationToken = authenticationToken;
        }
        public async Task<Response<User>> AuthenticateUser(LoginRequest loginRequest)
        {
            try
            {
                Response<User> response = await _userService.GetUserByUsername_Async(loginRequest.username);
                if (!response.Success ||  (response.Data != null && !BC.Verify(loginRequest.password, response.Data.Password)))
                {
                    return ResponseResult.Result<User>(false, "Credenciales inválidas");
                }
                string token = _authenticationToken.GenerateJwtToken(response.Data);
                response.Token = token;
                return response;
            }
            catch (Exception ex) {
                return ResponseResult.Result<User>(false, $"Error: {ex.Message}");
            }
        }

    }
}
