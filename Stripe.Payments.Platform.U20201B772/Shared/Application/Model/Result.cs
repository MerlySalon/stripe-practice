using Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Errors;

namespace Stripe.Payments.Platform.U20201B772.Shared.Application.Model;

/// <summary>
///     Result of an application operation: success with a value, or failure with an error.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <remarks>Merly Salon Puerta</remarks>
public class Result<T>
{
    private Result(bool isSuccess, T? value, Error error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public Error Error { get; }

    /// <summary>Creates a successful result.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A successful result.</returns>
    public static Result<T> Success(T value) => new(true, value, Error.None);

    /// <summary>Creates a failed result.</summary>
    /// <param name="error">The error.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure(Error error) => new(false, default, error);
}