using asirea_api.Models;
using asirea_api.Models.General;
using Google.Apis.Auth;

namespace asirea_api.IServices
{
    public interface IUserService
    {
        Task<Response<User>> FindOrCreateUserAsync(User user);
    }
}
