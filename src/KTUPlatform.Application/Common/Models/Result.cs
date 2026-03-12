namespace KTUPlatform.Application.Common.Models;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T Data { get; private set; } = default!;
    public string Error { get; private set; } = string.Empty;

    private Result(bool isSuccess, T data, string error)
    {
        IsSuccess = isSuccess;
        Data = data;
        Error = error;
    }

    public static Result<T> Success(T data)
    {
        return new Result<T>(true, data, string.Empty);
    }

    public static Result<T> Failure(string error)
    {
        return new Result<T>(false, default!, error);
    }
}
