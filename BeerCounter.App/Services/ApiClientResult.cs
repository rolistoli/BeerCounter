using System.Net;

namespace BeerCounter.App.Services;

public sealed class ApiClientResult
{
    private ApiClientResult(bool isSuccess, string? errorMessage, HttpStatusCode statusCode)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        StatusCode = statusCode;
    }

    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }
    public HttpStatusCode StatusCode { get; }

    public static ApiClientResult Success(HttpStatusCode statusCode)
    {
        return new ApiClientResult(true, null, statusCode);
    }

    public static ApiClientResult Failure(string errorMessage, HttpStatusCode statusCode)
    {
        return new ApiClientResult(false, errorMessage, statusCode);
    }
}
