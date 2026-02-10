namespace Common;

public sealed record Error(string Code, string Message);

internal static class ResponseGuards
{
    public static void Validate(bool isSuccess, Error? error)
    {
        if (isSuccess && error is not null)
            throw new ArgumentException("Success cannot have an error.");

        if (!isSuccess && error is null)
            throw new ArgumentException("Failure must have an error.");
    }
}

public sealed record Response
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }
    
    private Response(bool isSuccess, Error? error)
    {
        ResponseGuards.Validate(isSuccess, error);
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Response Success() => new(true, null);
    public static Response Failure(Error error) => new(false, error);
}


public sealed record Response<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public T? Value { get; }
    public Error? Error { get; }
    
    private Response(bool isSuccess, T? value, Error? error)
    {
        ResponseGuards.Validate(isSuccess, error);
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Response<T> Success(T value) => new(true, value, null);
    public static Response<T> Failure(Error error) => new(false, default, error);
}