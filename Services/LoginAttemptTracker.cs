using System;
using System.Collections.Concurrent;
using C__LOGIN.Configuration;
using C__LOGIN.Services.Contracts;
using Microsoft.Extensions.Options;

namespace C__LOGIN.Services;

/// <summary>
/// Implements a sliding-window lockout policy suitable for a single instance demo.
/// </summary>
public sealed class LoginAttemptTracker : ILoginAttemptTracker
{
    private readonly ConcurrentDictionary<string, AttemptInfo> _attempts = new(StringComparer.OrdinalIgnoreCase);
    private readonly SecurityOptions _options;

    public LoginAttemptTracker(IOptions<SecurityOptions> options)
    {
        _options = options.Value;
    }

    public bool IsLockedOut(string username, out TimeSpan remaining)
    {
        remaining = TimeSpan.Zero;
        if (!_attempts.TryGetValue(username, out var info))
        {
            return false;
        }

        if (info.LockedUntilUtc is { } lockedUntil && lockedUntil > DateTimeOffset.UtcNow)
        {
            remaining = lockedUntil - DateTimeOffset.UtcNow;
            return true;
        }

        return false;
    }

    public void RecordFailure(string username)
    {
        var info = _attempts.GetOrAdd(username, _ => new AttemptInfo());
        lock (info)
        {
            // Clear state if we have waited out the lockout window.
            if (info.LockedUntilUtc is { } lockedUntil && lockedUntil < DateTimeOffset.UtcNow)
            {
                info.ResetFailures();
            }

            if (DateTimeOffset.UtcNow - info.FirstFailureUtc > _options.AttemptWindow)
            {
                // Failures outside the sliding window no longer count toward lockout.
                info.ResetFailures();
            }

            info.Failures++;
            if (info.Failures >= _options.MaxFailedAttempts)
            {
                info.LockedUntilUtc = DateTimeOffset.UtcNow + _options.LockoutDuration;
            }
        }
    }

    public void RecordSuccess(string username)
    {
        _attempts.TryRemove(username, out _);
    }

    private sealed class AttemptInfo
    {
        public int Failures { get; set; }
        public DateTimeOffset FirstFailureUtc { get; private set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? LockedUntilUtc { get; set; }

        public void ResetFailures()
        {
            Failures = 0;
            FirstFailureUtc = DateTimeOffset.UtcNow;
            LockedUntilUtc = null;
        }
    }
}


