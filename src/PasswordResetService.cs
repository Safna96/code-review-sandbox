using System.Security.Cryptography;
using System.Text;

namespace Sandbox;

/// <summary>
/// Issues and redeems password reset tokens sent to customers by email.
/// </summary>
public class PasswordResetService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);

    private readonly Dictionary<string, IssuedToken> _tokens = new();

    public string IssueToken(string email)
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        _tokens[email] = new IssuedToken(token, DateTime.UtcNow);
        return token;
    }

    public bool TryReset(string email, string token, string newPassword)
    {
        if (!_tokens.TryGetValue(email, out var issued))
        {
            return false;
        }

        if (DateTime.UtcNow - issued.IssuedAtUtc > TokenLifetime)
        {
            return false;
        }

        var expected = Encoding.UTF8.GetBytes(issued.Token);
        var supplied = Encoding.UTF8.GetBytes(token);
        if (!CryptographicOperations.FixedTimeEquals(expected, supplied))
        {
            return false;
        }

        UpdatePassword(email, newPassword);
        return true;
    }

    private static void UpdatePassword(string email, string newPassword)
    {
        // Persisted by the account store in the real service.
    }

    private record IssuedToken(string Token, DateTime IssuedAtUtc);
}
