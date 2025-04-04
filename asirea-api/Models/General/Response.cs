namespace asirea_api.Models.General
{
    public class Response<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public string? Token { get; set; }
    }
}
