using System;

namespace C__LOGIN.Configuration;

/// <summary>
/// Holds the knobs for the custom lockout policy and session behavior.
/// The values are bound from configuration so they can be tuned without code changes.
/// </summary>
public sealed class SecurityOptions
{
    /// <summary>How many consecutive failures are tolerated before we lock the account.</summary>
    public int MaxFailedAttempts { get; set; } = 5;

    /// <summary>How long the account remains locked (in minutes).</summary>
    public int LockoutMinutes { get; set; } = 10;

    /// <summary>Sliding window that groups failures together (in minutes).</summary>
    public int AttemptWindowMinutes { get; set; } = 15;

    /// <summary>Whether the "Remember me" checkbox should be displayed.</summary>
    public bool AllowRememberMe { get; set; } = true;

    public TimeSpan LockoutDuration => TimeSpan.FromMinutes(Math.Max(LockoutMinutes, 1));

    public TimeSpan AttemptWindow => TimeSpan.FromMinutes(Math.Max(AttemptWindowMinutes, 1));
}
