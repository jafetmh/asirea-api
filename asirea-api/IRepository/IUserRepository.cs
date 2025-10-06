using asirea_api.Models;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IUserRepository
    {
        Task<Response<User>> FindUserByUsername(string username);
        Task<Response<User>> FindUserByEmail(string email);
        Task<Response<User>> CreateUser(User user);

    }
}
