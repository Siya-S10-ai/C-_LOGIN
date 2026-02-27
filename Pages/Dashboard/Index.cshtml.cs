using System;
using System.Collections.Generic;
using C__LOGIN.Models;
using C__LOGIN.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace C__LOGIN.Pages.Dashboard;

[Authorize]
public sealed class IndexModel : PageModel
{
    private readonly ILoginAuditService _auditService;
    private readonly IUserStore _userStore;

    public IndexModel(ILoginAuditService auditService, IUserStore userStore)
    {
        _auditService = auditService;
        _userStore = userStore;
    }

    [TempData]
    public string? StatusMessage { get; set; }

    public IReadOnlyCollection<LoginAuditEntry> RecentAttempts { get; private set; } = Array.Empty<LoginAuditEntry>();

    public IReadOnlyCollection<AppUser> KnownUsers { get; private set; } = Array.Empty<AppUser>();

    public void OnGet()
    {
        RecentAttempts = _auditService.GetRecent();
        KnownUsers = _userStore.GetAll();
    }
}
