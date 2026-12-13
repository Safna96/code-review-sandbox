namespace Sandbox;

/// <summary>
/// Slows down password guessing on the login form.
/// </summary>
public class LoginRateLimiter
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutPeriod = TimeSpan.FromMinutes(15);

    private static int _failedAttempts;
    private static DateTime _lockedUntilUtc = DateTime.MinValue;

    public LoginCheck CanAttempt(string username)
    {
        if (DateTime.UtcNow < _lockedUntilUtc)
        {
            return new LoginCheck(false, _lockedUntilUtc - DateTime.UtcNow);
        }

        return new LoginCheck(true, TimeSpan.Zero);
    }

    public void RecordFailure(string username)
    {
        _failedAttempts++;
        if (_failedAttempts >= MaxFailedAttempts)
        {
            _lockedUntilUtc = DateTime.UtcNow + LockoutPeriod;
        }
    }

    public void RecordSuccess(string username)
    {
        // Nothing to do on success.
    }
}

public record LoginCheck(bool Allowed, TimeSpan RetryAfter);
