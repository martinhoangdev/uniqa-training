namespace UsersApi.Core.Common;

/// <summary>Outcome of a business operation.</summary>
public enum ResultStatus
{
    Ok,
    NotFound,
    Conflict,
    Invalid,
}

/// <summary>Result of a business operation without a value.</summary>
public class Result
{
    private static readonly IReadOnlyDictionary<string, string[]> NoErrors =
        new Dictionary<string, string[]>();

    protected Result(ResultStatus status, string? error, IReadOnlyDictionary<string, string[]>? errors)
    {
        Status = status;
        Error = error;
        Errors = errors ?? NoErrors;
    }

    public ResultStatus Status { get; }

    public bool IsSuccess => Status == ResultStatus.Ok;

    /// <summary>Human readable reason for NotFound and Conflict.</summary>
    public string? Error { get; }

    /// <summary>Validation errors per field for Invalid.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public static Result Ok() => new(ResultStatus.Ok, null, null);

    public static Result NotFound(string? error = null) => new(ResultStatus.NotFound, error, null);

    public static Result Conflict(string error) => new(ResultStatus.Conflict, error, null);

    public static Result Invalid(IReadOnlyDictionary<string, string[]> errors) =>
        new(ResultStatus.Invalid, null, errors);

    public static Result Invalid(string field, string message) =>
        Invalid(new Dictionary<string, string[]> { [field] = [message] });

    /// <summary>Wraps a successful value.</summary>
    public static Result<T> Success<T>(T value) => new(ResultStatus.Ok, value, null, null);

    /// <summary>Converts a failed result into a typed one with the same status and errors.</summary>
    public Result<T> As<T>()
    {
        if (IsSuccess)
        {
            throw new InvalidOperationException("A successful result has no failure to convert.");
        }

        return new(Status, default, Error, Errors);
    }
}

/// <summary>Result of a business operation that returns a value on success.</summary>
public sealed class Result<T> : Result
{
    internal Result(ResultStatus status, T? value, string? error, IReadOnlyDictionary<string, string[]>? errors)
        : base(status, error, errors)
    {
        Value = value;
    }

    /// <summary>The value; set only when <see cref="Result.IsSuccess"/> is true.</summary>
    public T? Value { get; }

}
