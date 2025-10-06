using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.Models;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AsireaDbContext _context;
        public UserRepository(AsireaDbContext context)
        {
            _context = context;
        }

        public async Task<Response<User>> FindUserByEmail(string email)
        {
            try
            {
                User user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user == null) return ResponseResult.Result<User>(false, $"{email}, usuario no encontrado.");
                return ResponseResult.Result(true, default, user);
            }
            catch { throw; }
        }

        public async Task<Response<User>> CreateUser(User user)
        {
            try
            {
                await _context.Users.AddAsync(user);
                int entries = await _context.SaveChangesAsync();
                if(entries == 0) return ResponseResult.Result<User>(false, "Ha ocurrido un error al crear usuario.");
                return ResponseResult.Result<User>(true, "Usurio registrado correctamente.");
            }
            catch { throw; }
        }

        public async Task<Response<User>> FindUserByUsername(string username)
        {
            try
            {
                User user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
                if (user == null) return ResponseResult.Result<User>(false, $"{username}, usuario no encontrado.");
                return ResponseResult.Result(true, default, user);
            }catch { throw; }
        }
    }
}
