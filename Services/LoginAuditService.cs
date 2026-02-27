using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using C__LOGIN.Models;
using C__LOGIN.Services.Contracts;

namespace C__LOGIN.Services;

/// <summary>
/// Thread-safe rolling log that keeps the last few login attempts.
/// </summary>
public sealed class LoginAuditService : ILoginAuditService
{
    private const int MaxEntries = 50;
    private readonly ConcurrentQueue<LoginAuditEntry> _entries = new();

    public void Record(string username, bool isSuccessful, string message)
    {
        _entries.Enqueue(new LoginAuditEntry(DateTimeOffset.UtcNow, username, isSuccessful, message));
        while (_entries.Count > MaxEntries && _entries.TryDequeue(out _))
        {
        }
    }

    public IReadOnlyCollection<LoginAuditEntry> GetRecent(int take = 10)
    {
        return _entries
            .Reverse()
            .Take(take)
            .ToList();
    }
}

