using System.Security;
using asirea_api.General;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.General;
using Google.Apis.Auth;

namespace asirea_api.Services
{
    public class Authentication : IAuthentication
    {
        private readonly IUserService _userService;
        private readonly IAuthenticationToken _authenticationToken;
        public Authentication(IUserService userService, IAuthenticationToken authenticationToken) { 
            _userService = userService;
            _authenticationToken = authenticationToken;
        }
        public async Task<Response<User>> AuthenticateUser(User user)
        {
            try
            {
                Response<User> response = await _userService.FindOrCreateUserAsync(user);
                if (!response.Success) return ResponseResult.Result<User>(false, response.Message);
                string token =  _authenticationToken.GenerateJwtToken(user);
                return ResponseResult.Result(true, default, response.Data, token);

            }
            catch (Exception ex) {
                return ResponseResult.Result<User>(false, $"Error: {ex.Message}");
            }
        }

        public async Task<Response<User>> AuthenticateUserWithGoogle(string googleToken)
        {
            try
            {
                GoogleJsonWebSignature.Payload payload = await _authenticationToken.VerifyGoogleTokenAsync(googleToken);
                User user = new User() { Name = payload.Name, Email = payload.Email, Picture = payload.Picture };
                return await AuthenticateUser(user);

            }
            catch (SecurityException ex)
            {
                return ResponseResult.Result<User>(false, "Error al autenticarse con google");
            }
            catch (Exception ex) {
                return ResponseResult.Result<User>(false, "Error en el servidor");
            }
        }
    }
}
