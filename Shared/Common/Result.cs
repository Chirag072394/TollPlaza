namespace TollSystem.Shared.Common;

public sealed class Result<T>
{
    public bool IsSuccess { get; }

    public T? Value { get; }

    public string? Error { get; }

    public IReadOnlyList<string>? Errors { get; }

    private Result(bool isSuccess, T? value, string? error, IReadOnlyList<string>? errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(true, value, null, null);

    public static Result<T> Failure(string error) => new(false, default, error, null);

    public static Result<T> Failure(IReadOnlyList<string> errors)
    {
        string? summary = errors.Count > 0 ? errors[0] : "Validation failed";
        return new(false, default, summary, errors);
    }
}
