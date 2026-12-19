using System.Globalization;
using System.Text;

namespace StopScout.Domain.Formatting;

public static class SearchText
{
    /// <summary>Lower-cases and strips diacritics so "wyspianskiego" finds "Wyspiańskiego".</summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var decomposed = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                // "ł" has no canonical decomposition.
                builder.Append(character == 'ł' ? 'l' : character);
            }
        }

        return builder.ToString();
    }
}
