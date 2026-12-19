namespace Zerogate.API.Extensions;

public class Result<T>
{
    public bool Success { get; }

    public T? Data { get; }
    public Error Error { get; }


    private Result(bool success, T? data, Error error)
    {
        if (success && error != Error.None ||
            !success && error == Error.None)
        {
            throw new ArgumentException("Invalid error", nameof(error));
        }

        Success = success;
        Data = data;
        Error = error;
    }


    public static Result<T> Ok(T? data) => new Result<T>(true, data, Error.None);
    public static Result<T> Failure(Error error) => new Result<T>(false, default(T), error);
}