namespace VehicleRentalAPI.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; init; }

        public int StatusCode { get; init; }

        public string Message { get; init; } = string.Empty;

        public T? Data { get; init; }

        public static Result<T> Success(
            T data,
            string message)
        {
            return new Result<T>
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = message,
                Data = data
            };
        }

        public static Result<T> BadRequest(string message)
        {
            return new Result<T>
            {
                IsSuccess = false,
                StatusCode = 400,
                Message = message,
                Data = default
            };
        }

        public static Result<T> NotFound(string message)
        {
            return new Result<T>
            {
                IsSuccess = false,
                StatusCode = 404,
                Message = message,
                Data = default
            };
        }
    }
}