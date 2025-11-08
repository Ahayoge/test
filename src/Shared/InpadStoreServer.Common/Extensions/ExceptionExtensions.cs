using FluentValidation;
using InpadStoreServer.Common.Exceptions;
using InpadStoreServer.Common.Responses;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace InpadStoreServer.Common.Extensions;

public static class ErrorResponseExtensions
{
    /// <summary>
    /// Convert process exception to ErrorResponse
    /// </summary>
    /// <param name="data">Process exception</param>
    /// <returns></returns>
    public static ErrorResponse ToErrorResponse(this ProcessException data)
    {
        return new ErrorResponse(data.Code ?? string.Empty, data.Message, []);
    }

    /// <summary>
    /// Convert exception to ErrorResponse
    /// </summary>
    /// <param name="data">Exception</param>
    /// <returns></returns>
    public static ErrorResponse ToErrorResponse(this Exception data)
    {
        return new ErrorResponse(string.Empty, data.Message, []);
    }

    /// <summary>
    /// Convert forbid exception to ErrorResponse
    /// </summary>
    /// <param name="data">Exception</param>
    /// <returns></returns>
    public static ErrorResponse ToErrorResponse(this ForbidAccessException data)
    {
        return new ErrorResponse(data.Code, data.Message, []);
    }

    /// <summary>
    /// Convert validation exception to ErrorResponse
    /// </summary>
    /// <param name="data">Validation Exception</param>
    /// <returns></returns>
    public static ErrorResponse ToErrorResponse(this ValidationException data)
    {
        var errors = data.Errors.Select(e => new ErrorResponseFieldInfo(e.ErrorCode, e.PropertyName, e.ErrorMessage));
        var res = new ErrorResponse(string.Empty, string.Empty, errors);
        return res;
    }

    /// <summary>
    /// Convert ModelState to ErrorResponse
    /// </summary>
    /// <param name="data">ModelStateDictionary</param>
    /// <returns></returns>
    public static ErrorResponse ToErrorResponse(this ModelStateDictionary data)
    {
        var fieldErrors = new List<ErrorResponseFieldInfo>();
        foreach (var (field, state) in data)
            if (state.ValidationState == ModelValidationState.Invalid)
                fieldErrors.Add(new ErrorResponseFieldInfo(String.Empty, 
                    field.ToCamelCase(),
                    string.Join(", ", state.Errors.Select(x => x.ErrorMessage))));

        var res = new ErrorResponse(string.Empty, string.Empty, fieldErrors);

        return res;
    }
}