using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IServices
{
    public interface IAuthService
    {
        Task<Response<User>> AuthenticateUser(LoginRequest request);
        Task<Response<User>> AuthenticateUserWithGoogle(GoogleAuthRequest googleAuthRequest);
    }
}
