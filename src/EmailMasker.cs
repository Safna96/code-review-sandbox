namespace Sandbox;

/// <summary>
/// Masks customer email addresses before they are shown to support staff.
/// </summary>
public static class EmailMasker
{
    public static string Mask(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            return email;
        }

        var at = email.IndexOf('@');
        if (at <= 0)
        {
            return email;
        }

        var firstCharacter = email[0];
        var domain = email[at..];
        return $"{firstCharacter}***{domain}";
    }
}
