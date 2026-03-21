using asirea_api.Models;

namespace asirea_api.IServices
{
    public interface IAuthenticationToken
    {
        string GenerateJwtToken(User user);
    }
}
