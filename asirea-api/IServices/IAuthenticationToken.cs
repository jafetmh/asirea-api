using asirea_api.Models;
using Google.Apis.Auth;

namespace asirea_api.IServices
{
    public interface IAuthenticationToken
    {
        string GenerateJwtToken(User user);
        Task<GoogleJsonWebSignature.Payload> VerifyGoogleTokenAsync(string token);
    }
}
