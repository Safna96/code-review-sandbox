using System.Text.RegularExpressions;

namespace Sandbox;

/// <summary>
/// Turns article titles into URL slugs for the blog.
/// </summary>
public static partial class SlugGenerator
{
    public static string ToSlug(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var lower = title.ToLowerInvariant();
        var withoutPunctuation = Punctuation().Replace(lower, string.Empty);
        var hyphenated = Whitespace().Replace(withoutPunctuation.Trim(), "-");
        return hyphenated.Trim('-');
    }

    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex Punctuation();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
