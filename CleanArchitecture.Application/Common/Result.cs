
namespace CleanArchitecture.Application.Common
{
    public class Result<T>
    {
        public bool Success { get; private set; }
        public T? Data { get; private set; }
        public string? Error { get; private set; }

        public static Result<T> Ok(T data) => new()
        {
            Success = true,
            Data = data
        };

        public static Result<T> Fail(string error) => new()
        {
            Success = false,
            Error = error
        };
    }

    // Result ไม่มี data
    // public class Result
    // {
    //     public bool Success { get; private set; }
    //     public string? Error { get; private set; }
    //     public string? Message { get; private set; }

    //     public static Result Ok(string? message = null) => new()
    //     {
    //         Success = true,
    //         Message = message
    //     };

    //     public static Result Fail(string error) => new()
    //     {
    //         Success = false,
    //         Error = error
    //     };
    // }
}