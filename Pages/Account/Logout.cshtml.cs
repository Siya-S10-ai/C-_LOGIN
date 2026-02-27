using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace C__LOGIN.Pages.Account;

[Authorize]
public sealed class LogoutModel : PageModel
{
    [TempData]
    public string? StatusMessage { get; set; }

    public IActionResult OnGet() => RedirectToPage("/Dashboard/Index");

    public async Task<IActionResult> OnPostAsync()
    {
        // POST + antiforgery helps protect sign-out from CSRF.
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        StatusMessage = "You signed out safely.";
        return RedirectToPage("/Index");
    }
}
