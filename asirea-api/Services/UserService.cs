using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.General;

namespace asirea_api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Response<User>> FindOrCreateUserAsync(User user)
        {
            try
            {
                Response<User> response = await _userRepository.FindUserByEmail(user.Email);
                if (!response.Success)
                {
                    Response<User> createUserResponse = await _userRepository.CreateUser(user);
                    if (!createUserResponse.Success) return ResponseResult.Result<User>(false, createUserResponse.Message);
                    return ResponseResult.Result(true, string.Empty, user);
                }
                return ResponseResult.Result<User>(true, default, response.Data);
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                return ResponseResult.Result<User>(false, ex.Message);
            }
        }
    }
}
