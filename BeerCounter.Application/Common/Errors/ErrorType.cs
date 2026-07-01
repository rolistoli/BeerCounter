namespace BeerCounter.Application.Common.Errors;

public enum ErrorType
{
    None = 0,
    Validation = 1,
    Conflict = 2,
    Unauthorized = 3,
    NotFound = 4
}
