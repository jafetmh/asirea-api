
using asirea_api.Models.General;

namespace asirea_api.General
{
    public static class ResponseResult
    {
        public static Response<T> Result<T>(bool success, string? message, T data = default, string? token = default)
        {
            return new Response<T>
            {
                Success = success,
                Message = message,
                Data = data,
                Token = token
            };
        }
    }
}
