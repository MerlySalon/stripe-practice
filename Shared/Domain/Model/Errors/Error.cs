namespace Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Errors;

/// <summary>
///     Classification of domain errors.
/// </summary>
public enum EErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Forbidden = 4
}

/// <summary>
///     Represents a domain error. The <paramref name="Code" /> is also used as the localization key.
/// </summary>
/// <param name="Code">Unique error code (resource key).</param>
/// <param name="Message">Default error message in English.</param>
/// <param name="Type">Error classification.</param>
/// <remarks>Merly Salon Puerta</remarks>
public record Error(string Code, string Message, EErrorType Type = EErrorType.Failure)
{
    /// <summary>Represents the absence of an error.</summary>
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error Validation(string code, string message) => new(code, message, EErrorType.Validation);
    public static Error NotFound(string code, string message) => new(code, message, EErrorType.NotFound);
    public static Error Conflict(string code, string message) => new(code, message, EErrorType.Conflict);
    public static Error Forbidden(string code, string message) => new(code, message, EErrorType.Forbidden);
}