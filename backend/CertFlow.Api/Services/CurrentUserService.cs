using CertFlow.Api.Data;
using CertFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Services;

public interface ICurrentUserService
{
    Task<AppUser> GetAsync();
}

public class CurrentUserService(IHttpContextAccessor accessor, CertFlowDbContext db) : ICurrentUserService
{
    public async Task<AppUser> GetAsync()
    {
        // MVP shortcut: the frontend supplies the current identity.
        var email = accessor.HttpContext?.Request.Headers["X-User-Email"].FirstOrDefault() ?? "employee@company.local";
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (user is null) throw new InvalidOperationException($"Unknown demo user: {email}");
        return user;
    }
}
