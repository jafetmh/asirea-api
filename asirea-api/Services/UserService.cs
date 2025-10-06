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

        public async Task<Response<User>> CreateUser_Async(User user)
        {
            try
            {
                string pswdHash = BC.HashPassword(user.Password);
                user.Password = pswdHash;
                Response<User> response = await _userRepository.CreateUser(user);
                return response;
            }
            catch (Exception ex)
            {
                return ResponseResult.Result<User>(false, ex.Message);
            }
        }

        public async Task<Response<User>> GetUserByEmail_Async(string email)
        {
            try
            {
                return await _userRepository.FindUserByEmail(email);
            }
            catch (Exception ex)
            {
                return ResponseResult.Result<User>(false, $"Error: {ex.Message}");
            }
        }

        public async Task<Response<User>> GetUserByUsername_Async(string username)
        {
            try
            {
                return await _userRepository.FindUserByUsername(username);
            }
            catch (Exception ex)
            {
                return ResponseResult.Result<User>(false, $"Error: {ex.Message}");   
            }
        }
    }
}
