namespace ClinicApi.Services;

public enum Error { None, Invalid, NotFound, Conflict }

public record Result<T>(T? Value, Error Error = Error.None, string? Message = null)
{
    public static Result<T> Ok(T value) => new(value);
    public static Result<T> Fail(Error error, string message) => new(default, error, message);
}
