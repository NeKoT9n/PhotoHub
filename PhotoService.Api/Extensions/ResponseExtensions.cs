using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using PhotoService.Api.Dto;
using PhotoService.Domain.ValueTypes.Validation;

namespace PhotoService.Api.Extensions;

public static class ResponseExtensions
{
    public static ActionResult ToValidationErrorResponse(this ValidationResult result)
    {
        if(result.IsValid)
            throw new InvalidOperationException("Result is valid");
        
        var errors = result.Errors.Select(validationError =>
        {
            var error = validationError.CustomState as Error;
        
            var code = error?.Code ?? "validation.error";
            var message = error?.Message ?? validationError.ErrorMessage;

            return new ResponseError(code, message, validationError.PropertyName);
        });
        
        return new ObjectResult(Envelope.Error(errors))
        {
            StatusCode = StatusCodes.Status400BadRequest
        };
    }
}