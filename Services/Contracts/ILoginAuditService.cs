using System.Collections.Generic;
using C__LOGIN.Models;

namespace C__LOGIN.Services.Contracts;

/// <summary>
/// Keeps a rolling snapshot of login attempts so we can explain what happened to the learner.
/// </summary>
public interface ILoginAuditService
{
    void Record(string username, bool isSuccessful, string message);
    IReadOnlyCollection<LoginAuditEntry> GetRecent(int take = 10);
}
