using System;

namespace C__LOGIN.Models;

/// <summary>
/// Lightweight audit trail entry that records when a login was attempted and the outcome.
/// </summary>
public sealed record LoginAuditEntry(DateTimeOffset Timestamp, string Username, bool IsSuccessful, string Message);
