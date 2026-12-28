namespace MiniAcademy.Common;

public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public T? Data { get; }

    private Result(bool ok, string? message, T? data)
        => (IsSuccess, Message, Data) = (ok, message, data);

    public static Result<T> Success(T data, string? message = null)
        => new(true, message, data);

    public static Result<T> Failure(string message)
        => new(false, message, default);
}