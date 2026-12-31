using ClinicApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers;

[ApiController]
public abstract class ApiController : ControllerBase
{
    // Registering a validator doesn't run it, so every POST calls this.
    protected async Task<ActionResult?> Validate<T>(IValidator<T> validator, T dto)
    {
        var result = await validator.ValidateAsync(dto);
        return result.IsValid ? null : BadRequest(new ValidationProblemDetails(result.ToDictionary()));
    }

    protected ObjectResult Failure<T>(Result<T> result) => Problem(
        detail: result.Message,
        statusCode: result.Error switch
        {
            Error.NotFound => StatusCodes.Status404NotFound,
            Error.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        });
}
