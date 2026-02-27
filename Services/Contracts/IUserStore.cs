using System.Collections.Generic;
using C__LOGIN.Models;

namespace C__LOGIN.Services.Contracts;

/// <summary>
/// Abstraction over the user backing store so the UI layer never learns how passwords are persisted.
/// </summary>
public interface IUserStore
{
    bool TryValidateUser(string username, string password, out AppUser? user);
    AppUser? Find(string username);
    IReadOnlyCollection<AppUser> GetAll();
}
