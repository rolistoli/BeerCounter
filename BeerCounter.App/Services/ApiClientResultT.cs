using System.Net;

namespace BeerCounter.App.Services;

public sealed class ApiClientResult<T>
{
    private ApiClientResult(T? value, bool isSuccess, string? errorMessage, HttpStatusCode statusCode)
    {
        Value = value;
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        StatusCode = statusCode;
    }

    public T? Value { get; }
    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }
    public HttpStatusCode StatusCode { get; }

    public static ApiClientResult<T> Success(T value, HttpStatusCode statusCode)
    {
        return new ApiClientResult<T>(value, true, null, statusCode);
    }

    public static ApiClientResult<T> Failure(string errorMessage, HttpStatusCode statusCode)
    {
        return new ApiClientResult<T>(default, false, errorMessage, statusCode);
    }
}
