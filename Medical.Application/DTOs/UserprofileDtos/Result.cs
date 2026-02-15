

namespace Medical.Application.DTOs.UserprofileDtos
{
    public class Result<T>
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }
        public string? Message { get; set; } 

        public static Result<T> Success(T data, string msg = "")
            => new() { IsSuccess = true, Data = data, Message = msg };

        public static Result<T> Failure(string msg)
            => new() { IsSuccess = false, Message = msg };
    }
}
