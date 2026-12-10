using Humanizer;

namespace Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     String extensions used by the database naming strategy.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public static class StringExtensions
{
    /// <summary>Converts a PascalCase text to snake_case.</summary>
    /// <param name="text">The text to convert.</param>
    /// <returns>The snake_case text.</returns>
    public static string ToSnakeCase(this string text)
    {
        return new string(Convert(text.GetEnumerator()).ToArray());

        static IEnumerable<char> Convert(CharEnumerator e)
        {
            if (!e.MoveNext()) yield break;

            yield return char.ToLower(e.Current);

            while (e.MoveNext())
                if (char.IsUpper(e.Current))
                {
                    yield return '_';
                    yield return char.ToLower(e.Current);
                }
                else
                {
                    yield return e.Current;
                }
        }
    }

    /// <summary>Converts a text to its plural form.</summary>
    /// <param name="text">The text to convert.</param>
    /// <returns>The pluralized text.</returns>
    public static string ToPlural(this string text)
    {
        return text.Pluralize(false);
    }
}