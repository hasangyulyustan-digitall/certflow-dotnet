using CertFlow.Api.Data;
using CertFlow.Api.DTOs;
using CertFlow.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Controllers;

[ApiController]
[Route("api/certificates")]
public class CertificatesController(CertFlowDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search, [FromQuery] string? category, [FromQuery] string? vendor)
    {
        var query = db.Certificates.AsNoTracking().Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.ToLower().Contains(search.ToLower()) || (x.ExamCode != null && x.ExamCode.ToLower().Contains(search.ToLower())));
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.Category == category);
        if (!string.IsNullOrWhiteSpace(vendor)) query = query.Where(x => x.Vendor == vendor);
        return Ok(await query.OrderBy(x => x.Vendor).ThenBy(x => x.Name).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCertificateRequest request)
    {
        var certificate = new Certificate
        {
            Id = Guid.NewGuid(), Name = request.Name, Vendor = request.Vendor, Category = request.Category,
            Level = request.Level, ExamCode = request.ExamCode, DefaultExamCost = request.DefaultExamCost,
            Currency = request.Currency, BonusAmount = request.BonusAmount, ValidityMonths = request.ValidityMonths,
            RequiresManagerApproval = request.RequiresManagerApproval, OfficialUrl = request.OfficialUrl, Description = request.Description
        };
        db.Certificates.Add(certificate);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = certificate.Id }, certificate);
    }
}
