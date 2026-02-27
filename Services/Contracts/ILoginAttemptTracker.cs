using System;

namespace C__LOGIN.Services.Contracts;

/// <summary>
/// Tracks failed attempts and surfaces lockout status.
/// </summary>
public interface ILoginAttemptTracker
{
    bool IsLockedOut(string username, out TimeSpan remaining);
    void RecordFailure(string username);
    void RecordSuccess(string username);
}
