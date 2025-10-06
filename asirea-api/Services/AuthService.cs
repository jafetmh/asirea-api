using System.Security;
using asirea_api.General;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Google.Apis.Auth;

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

        public async Task<Response<User>> AuthenticateUserWithGoogle(GoogleAuthRequest googleAuthRequest)
        {

            try
            {
                GoogleJsonWebSignature.Payload payload = await _authenticationToken.VerifyGoogleTokenAsync(googleAuthRequest.Token);
                //if (!payload.Email.EndsWith("@asirea.org")) return ResponseResult.Result<User>(false, "Cuenta no valida");

                User user = new User() { Name = payload.Name, Email = payload.Email, Picture = payload.Picture };
                var response =  await _userService.GetUserByEmail_Async(user.Email);
                if (!response.Success)
                {
                   response = await _userService.CreateUser_Async(user);
                }
                if(response.Success)
                {
                    string token = _authenticationToken.GenerateJwtToken(user);
                    response.Token = token;
                }
                return response;
            }
            catch (SecurityException ex)
            {
                return ResponseResult.Result<User>(false, $"Error al autenticarse con google; Error: {ex.Message}");
            }
            catch (Exception ex) {
                return ResponseResult.Result<User>(false, "Error en el servidor");
            }
        }
    }
}
