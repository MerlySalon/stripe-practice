using System.Text.RegularExpressions;

namespace Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>
///     String extensions used for route naming.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public static partial class StringExtensions
{
    /// <summary>Converts a PascalCase text to kebab-case.</summary>
    /// <param name="text">The text to convert.</param>
    /// <returns>The kebab-case text.</returns>
    public static string ToKebabCase(this string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        return KebabCaseRegex().Replace(text, "-$1").Trim().ToLower();
    }

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", RegexOptions.Compiled)]
    private static partial Regex KebabCaseRegex();
}