using System.Text.Json;

namespace Sandbox;

/// <summary>
/// Writes an audit trail of account actions for the compliance team.
/// </summary>
public class AuditLogger
{
    private readonly TextWriter _log;

    public AuditLogger(TextWriter log) => _log = log;

    public void Record(string userId, string action, AccountRequest request)
    {
        var entry = new
        {
            UserId = userId,
            Action = action,
            AtUtc = DateTime.UtcNow,
            Request = request,
        };

        _log.WriteLine(JsonSerializer.Serialize(entry));
    }
}

public record AccountRequest(string Email, string Password, string? DisplayName);
