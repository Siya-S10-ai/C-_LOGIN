using System;
using System.Security.Cryptography;

namespace C__LOGIN.Services;

/// <summary>
/// Wraps PBKDF2 so it is trivial to reason about hashing and verification in the lesson.
/// </summary>
public static class SecurePasswordHasher
{
    private const int SaltSize = 16; // 128-bit salt keeps rainbow tables at bay.
    private const int HashSize = 32; // 256-bit hash pairs nicely with SHA256.
    private const int Iterations = 100_000;

    public static (string Hash, string Salt) HashPassword(string password)
    {
        using var deriveBytes = new Rfc2898DeriveBytes(password, SaltSize, Iterations, HashAlgorithmName.SHA256);
        var salt = Convert.ToBase64String(deriveBytes.Salt);
        var hashBytes = deriveBytes.GetBytes(HashSize);
        return (Convert.ToBase64String(hashBytes), salt);
    }

    public static bool Verify(string password, string salt, string expectedHash)
    {
        var saltBytes = Convert.FromBase64String(salt);
        using var deriveBytes = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        var computedBytes = deriveBytes.GetBytes(HashSize);
        var expectedBytes = Convert.FromBase64String(expectedHash);
        return CryptographicOperations.FixedTimeEquals(computedBytes, expectedBytes);
    }
}
