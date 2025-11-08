using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.Enums;
using Microsoft.AspNetCore.Http;
using IResult = Microsoft.AspNetCore.Http.IResult;

namespace InpadStoreServer.Common.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(this Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }
        
        var error = result.Errors.FirstOrDefault();
        if (error is null)
        {
            throw new ArgumentException("The result field must contains at least one error.", nameof(result));
        }
        
        return Results.Problem(
            statusCode: GetStatusCode(error.ErrorType),
            title: GetTitle(error.ErrorType),
            extensions: new Dictionary<string, object?>
            {
                { "errors", new[] { result.Errors } }
            });
    }

    private static int GetStatusCode(ErrorType errorType)
    {
        switch (errorType)
        {
            case ErrorType.Validation:
                return StatusCodes.Status400BadRequest;
            case ErrorType.NotFound:
                return StatusCodes.Status404NotFound;
            case ErrorType.Conflict:
                return StatusCodes.Status409Conflict;
            case ErrorType.Forbidden:
                return StatusCodes.Status403Forbidden;
            default:    
                return StatusCodes.Status500InternalServerError;
        }
    }

    private static string GetTitle(ErrorType errorType)
    {
        switch (errorType)
        {
            case ErrorType.Validation:
                return "Bad request";
            case ErrorType.NotFound:
                return "Not found";
            case ErrorType.Conflict:
                return "Conflict";
            default:    
                return "Server failure";
        }
    }
}