namespace GestorTareas.Shared.Common
{
    public class Result
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;

        public static Result Ok() => new() { Success = true };
        public static Result Conflict(string msg) => new() { Success = false, Message = msg };
        public static Result NotFound(string msg) => new() { Success = false, Message = msg };
    }
    
    public class Result<T> : Result
    {
        public T? Data { get; init; }
        
        public static Result<T> Ok(T data) => new() { Success = true, Data = data };
        public static Result<T> Conflict(string msg) => new() { Success = false, Message = msg };
        public static Result<T> NotFound(string msg) => new() { Success = false, Message = msg };
    }
}
