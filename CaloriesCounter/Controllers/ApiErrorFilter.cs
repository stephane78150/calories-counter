using CaloriesCounter.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CaloriesCounter.Controllers;

/// <summary>The body of an error answer: the French message the SPA shows (ADR 0008).</summary>
public record ErrorBody(string Message);

/// <summary>
/// Turns the domain's messages into answers: a rejected value is 400, a broken reference file is 500.
/// Both carry the French message in an <see cref="ErrorBody"/>, and nothing is saved when they are raised.
/// </summary>
public class ApiErrorFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var status = context.Exception switch
        {
            InvalidValueException => StatusCodes.Status400BadRequest,
            InvalidDataException => StatusCodes.Status500InternalServerError,
            _ => (int?)null,
        };
        if (status is not { } code)
        {
            return;
        }

        context.Result = new ObjectResult(new ErrorBody(context.Exception.Message)) { StatusCode = code };
        context.ExceptionHandled = true;
    }
}
