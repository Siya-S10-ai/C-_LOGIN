using System;
using System.Collections.Generic;
using System.Linq;
using C__LOGIN.Models;
using C__LOGIN.Services.Contracts;

namespace C__LOGIN.Services;

/// <summary>
/// Provides a tiny in-memory directory that behaves like a backing store for the learning exercise.
/// </summary>
public sealed class InMemoryUserStore : IUserStore
{
    private readonly Dictionary<string, AppUser> _users;

    public InMemoryUserStore()
    {
        _users = SeedUsers()
            .ToDictionary(user => user.Username, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<AppUser> GetAll() => _users.Values.ToList();

    public AppUser? Find(string username) =>
        _users.TryGetValue(username, out var user) ? user : null;

    public bool TryValidateUser(string username, string password, out AppUser? user)
    {
        user = null;
        if (!_users.TryGetValue(username, out var storedUser))
        {
            return false;
        }

        var isValid = SecurePasswordHasher.Verify(password, storedUser.PasswordSalt, storedUser.PasswordHash);
        if (!isValid)
        {
            return false;
        }

        user = storedUser;
        return true;
    }

    private static IEnumerable<AppUser> SeedUsers()
    {
        // Hard-code a few demo accounts so that the assessment can run without a database.
        yield return CreateUser("mentor@umuzi.com", "SecureMentor!42", "Mentor Maseko", "Administrator");
        yield return CreateUser("learner@umuzi.com", "LearnSecure#8", "Learner Lindi", "Analyst");
        yield return CreateUser("ops@umuzi.com", "OpsShield$9", "Operations Obi", "Support");
    }

    private static AppUser CreateUser(string username, string password, string displayName, string role)
    {
        var (hash, salt) = SecurePasswordHasher.HashPassword(password);
        return new AppUser
        {
            Username = username,
            DisplayName = displayName,
            Role = role,
            PasswordHash = hash,
            PasswordSalt = salt
        };
    }
}
