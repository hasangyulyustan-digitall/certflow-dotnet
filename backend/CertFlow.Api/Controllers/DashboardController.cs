using CertFlow.Api.Data;
using CertFlow.Api.Models;
using CertFlow.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(CertFlowDbContext db, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var user = await currentUser.GetAsync();
        var mine = db.EmployeeCertifications.Where(x => x.EmployeeId == user.Id);
        var claims = db.Claims.Where(x => x.EmployeeId == user.Id);
        return Ok(new
        {
            user.FullName,
            user.Role,
            planned = await mine.CountAsync(x => x.Status == CertificationStatus.Planned || x.Status == CertificationStatus.InProgress),
            passed = await mine.CountAsync(x => x.Status == CertificationStatus.Passed),
            pendingClaims = await claims.CountAsync(x => x.Status != ClaimStatus.Paid && x.Status != ClaimStatus.Rejected),
            paidAmount = await claims.Where(x => x.Status == ClaimStatus.Paid).SumAsync(x => x.Amount)
        });
    }
}
