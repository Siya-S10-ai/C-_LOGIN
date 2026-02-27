namespace C__LOGIN.Models;

/// <summary>
/// Minimal representation of a user account for the assessment scenario.
/// We only keep what the UI needs plus the hashed credentials.
/// </summary>
public sealed class AppUser
{
    public required string Username { get; init; }
    public required string DisplayName { get; init; }
    public required string Role { get; init; }
    public required string PasswordHash { get; init; }
    public required string PasswordSalt { get; init; }
}
