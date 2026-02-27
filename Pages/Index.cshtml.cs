using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Threading.Tasks;
using C__LOGIN.Configuration;
using C__LOGIN.Models;
using C__LOGIN.Services.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace C__LOGIN.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IUserStore _userStore;
    private readonly ILoginAttemptTracker _attemptTracker;
    private readonly ILoginAuditService _auditService;
    private readonly SecurityOptions _securityOptions;

    public IndexModel(
        IUserStore userStore,
        ILoginAttemptTracker attemptTracker,
        ILoginAuditService auditService,
        IOptions<SecurityOptions> securityOptions)
    {
        _userStore = userStore;
        _attemptTracker = attemptTracker;
        _auditService = auditService;
        _securityOptions = securityOptions.Value;
    }

    [BindProperty]
    public CredentialInput Input { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public bool IsLockedOut { get; private set; }

    public TimeSpan LockoutRemaining { get; private set; }

    public SecurityOptions Security => _securityOptions;

    public bool AllowRememberMe => _securityOptions.AllowRememberMe;

    public void OnGet()
    {
        Input.RememberMe = _securityOptions.AllowRememberMe;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var username = (Input.Username ?? string.Empty).Trim();

        if (_attemptTracker.IsLockedOut(username, out var remaining))
        {
            IsLockedOut = true;
            LockoutRemaining = remaining;
            ModelState.AddModelError(string.Empty, $"The account is temporarily locked. Try again in {remaining:mm\\:ss}.");
            _auditService.Record(username, false, "Blocked by lockout policy");
            return Page();
        }

        if (_userStore.TryValidateUser(username, Input.Password, out var user))
        {
            _attemptTracker.RecordSuccess(username);
            await SignInAsync(user!, Input.RememberMe && AllowRememberMe);
            _auditService.Record(username, true, "Signed in successfully");
            StatusMessage = $"Welcome back, {user!.DisplayName}!";
            return RedirectToPage("/Dashboard/Index");
        }

        _attemptTracker.RecordFailure(username);
        _auditService.Record(username, false, "Invalid credentials");
        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return Page();
    }

    private async Task SignInAsync(AppUser user, bool isPersistent)
    {
        // Creating explicit claims teaches how cookie authentication builds an identity.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Username),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var properties = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
    }

    public sealed class CredentialInput
    {
        [Required]
        [EmailAddress(ErrorMessage = "Use a valid email address")]
        [Display(Name = "Email address")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Passwords must be 8-64 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember this device")]
        public bool RememberMe { get; set; }
    }
}


