# Secure Login Lab

A Razor Pages (.NET 8) application built for the Umuzi assessment. It demonstrates a complete authentication flow with password hashing, cookie-based sessions, lockout enforcement, and an audit dashboard.

## Features
- **Custom authentication pipeline** using cookie middleware and strongly-typed claims.
- **PBKDF2 hashing helper** that salts, iterates, and compares passwords using constant-time checks.
- **Account lockout service** with configurable thresholds to slow brute-force attempts.
- **Audit dashboard** that lists recent login attempts and the available demo accounts.
- **UI/UX polish**: gradient background, glassmorphism cards, contextual banners, and responsive layout.

## Demo credentials
Use any of the following when testing locally:

| Email                | Password          | Role         |
|---------------------|-------------------|--------------|
| mentor@umuzi.com    | SecureMentor!42   | Administrator|
| learner@umuzi.com   | LearnSecure#8     | Analyst      |
| ops@umuzi.com       | OpsShield$9       | Support      |

## Getting started
```bash
# restore dependencies
cd C#_LOGIN
dotnet restore

# run the application
dotnet run
```
Browse to https://localhost:5001 (or the HTTP port shown in the console). The landing page hosts the secure login form. After signing in you will be redirected to `/Dashboard`.

## Configuration knobs
`appsettings.json` contains the `Security` section:

```json
"Security": {
  "MaxFailedAttempts": 5,
  "LockoutMinutes": 10,
  "AttemptWindowMinutes": 15,
  "AllowRememberMe": true
}
```

Adjust these values to experiment with stricter or more lenient policies.

## Project layout
- `Configuration/` – strongly-typed options for the lockout policy.
- `Models/` – simple records for users and audit entries.
- `Services/` – hashing helper, in-memory user store, lockout tracker, and audit log service.
- `Pages/` – Razor Pages for the login screen, dashboard, and logout endpoint.
- `wwwroot/css/site.css` – custom look-and-feel that matches the assessment brief.

## Further reading
- [Cookie authentication in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/cookie)
- [Razor Pages authorization conventions](https://learn.microsoft.com/aspnet/core/security/authorization/razor-pages)
- [DataAnnotations reference](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations)

Feel free to extend the sample by wiring a real database, sending audit entries to Application Insights, or replacing the in-memory store with ASP.NET Core Identity.
