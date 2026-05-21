using CertFlow.Api.Data;
using CertFlow.Api.DTOs;
using CertFlow.Api.Models;
using CertFlow.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Controllers;

[ApiController]
[Route("api/my-certifications")]
public class EmployeeCertificationsController(CertFlowDbContext db, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var user = await currentUser.GetAsync();
        var allMine = await db.EmployeeCertifications
            .Include(x => x.Certificate)
            .Where(x => x.EmployeeId == user.Id)
            .ToListAsync();

        var data = allMine
            .OrderByDescending(x => x.CreatedAt)
            .ToList();
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> AssignToMe(AssignCertificateRequest request)
    {
        var user = await currentUser.GetAsync();
        var exists = await db.EmployeeCertifications.AnyAsync(x => x.EmployeeId == user.Id && x.CertificateId == request.CertificateId && x.Status != CertificationStatus.Cancelled);
        if (exists) return Conflict("This certificate is already assigned to you.");

        var item = new EmployeeCertification
        {
            Id = Guid.NewGuid(), EmployeeId = user.Id, CertificateId = request.CertificateId,
            TargetDate = request.TargetDate, Status = CertificationStatus.Planned, AssignedById = user.Id
        };
        db.EmployeeCertifications.Add(item);
        await db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpPost("{id:guid}/passed")]
    public async Task<IActionResult> MarkPassed(Guid id, MarkCertificationPassedRequest request)
    {
        var user = await currentUser.GetAsync();
        var item = await db.EmployeeCertifications.Include(x => x.Certificate).FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == user.Id);
        if (item is null) return NotFound();
        item.Status = CertificationStatus.Passed;
        item.CompletedAt = request.CompletedAt;
        item.ExpiryDate = item.Certificate.ValidityMonths.HasValue ? request.CompletedAt.AddMonths(item.Certificate.ValidityMonths.Value) : null;
        await db.SaveChangesAsync();
        return Ok(item);
    }
}
