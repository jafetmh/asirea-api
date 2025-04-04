using asirea_api.Models;
using asirea_api.Models.General;

namespace asirea_api.IServices
{
    public interface IAuthentication
    {
        Task<Response<User>> AuthenticateUser(User user);
        Task<Response<User>> AuthenticateUserWithGoogle(string googleToken);
    }
}
