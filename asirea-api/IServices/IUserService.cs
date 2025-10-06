using asirea_api.Models;
using asirea_api.Models.General;

namespace asirea_api.IServices
{
    public interface IUserService
    {
        Task<Response<User>> GetUserByEmail_Async(string email);
        Task<Response<User>> GetUserByUsername_Async(string username);
        Task<Response<User>> CreateUser_Async(User user);
    }
}
