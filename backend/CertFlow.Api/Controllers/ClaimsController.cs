using CertFlow.Api.Data;
using CertFlow.Api.DTOs;
using CertFlow.Api.Models;
using CertFlow.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Controllers;

[ApiController]
[Route("api/claims")]
public class ClaimsController(CertFlowDbContext db, ICurrentUserService currentUser, IWebHostEnvironment env, IConfiguration config) : ControllerBase
{
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var user = await currentUser.GetAsync();
        var data = await db.Claims.Include(x => x.EmployeeCertification).ThenInclude(x => x.Certificate)
            .Include(x => x.Evidence).Include(x => x.ApprovalSteps)
            .Where(x => x.EmployeeId == user.Id).OrderByDescending(x => x.SubmittedAt).ToListAsync();
        return Ok(data);
    }

    [HttpGet("pending-approvals")]
    public async Task<IActionResult> PendingApprovals()
    {
        var user = await currentUser.GetAsync();
        var all = await db.Claims.Include(x => x.Employee).Include(x => x.EmployeeCertification).ThenInclude(x => x.Certificate)
            .Include(x => x.ApprovalSteps)
            .Where(c => c.Status != ClaimStatus.Paid && c.Status != ClaimStatus.Rejected && c.Status != ClaimStatus.ReturnedForCorrection)
            .OrderBy(x => x.SubmittedAt).ToListAsync();

        var data = all.Where(c =>
        {
            var currentStep = c.ApprovalSteps.OrderBy(s => s.StepOrder).FirstOrDefault(s => s.Decision == ApprovalDecision.Pending);
            return currentStep != null && (currentStep.ApproverRole == user.Role || user.Role == UserRole.Admin);
        });
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateClaimRequest request)
    {
        var user = await currentUser.GetAsync();
        var cert = await db.EmployeeCertifications.FirstOrDefaultAsync(x => x.Id == request.EmployeeCertificationId && x.EmployeeId == user.Id);
        if (cert is null) return BadRequest("Employee certification not found for current user.");

        var claim = new Claim
        {
            Id = Guid.NewGuid(), EmployeeId = user.Id, EmployeeCertificationId = request.EmployeeCertificationId,
            ClaimType = request.ClaimType, Amount = request.Amount, Currency = request.Currency,
            PaymentDate = request.PaymentDate, Description = request.Description, Status = ClaimStatus.Submitted,
            SubmittedAt = DateTime.UtcNow,
            ApprovalSteps = new List<ApprovalStep>
            {
                new() { Id = Guid.NewGuid(), StepOrder = 1, ApproverRole = UserRole.Manager },
                new() { Id = Guid.NewGuid(), StepOrder = 2, ApproverRole = UserRole.Hr },
                new() { Id = Guid.NewGuid(), StepOrder = 3, ApproverRole = UserRole.Finance }
            }
        };
        db.Claims.Add(claim);
        await db.SaveChangesAsync();
        return Ok(claim);
    }

    [HttpPost("{id:guid}/evidence")]
    public async Task<IActionResult> UploadEvidence(Guid id, IFormFile file, [FromForm] EvidenceType evidenceType)
    {
        var user = await currentUser.GetAsync();
        var claim = await db.Claims.FirstOrDefaultAsync(x => x.Id == id && x.EmployeeId == user.Id);
        if (claim is null) return NotFound();
        if (file.Length == 0) return BadRequest("Empty file.");

        var root = Path.Combine(env.ContentRootPath, config["FileStorage:RootPath"] ?? "uploads");
        Directory.CreateDirectory(root);
        var storedName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        await using var stream = System.IO.File.Create(Path.Combine(root, storedName));
        await file.CopyToAsync(stream);

        var evidence = new Evidence
        {
            Id = Guid.NewGuid(), ClaimId = id, FileName = file.FileName, StoredFileName = storedName,
            ContentType = file.ContentType, SizeBytes = file.Length, EvidenceType = evidenceType, UploadedById = user.Id
        };
        db.Evidence.Add(evidence);
        await db.SaveChangesAsync();
        return Ok(evidence);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Decide(Guid id, ApprovalRequest request)
    {
        var user = await currentUser.GetAsync();
        var claim = await db.Claims.Include(x => x.ApprovalSteps).FirstOrDefaultAsync(x => x.Id == id);
        if (claim is null) return NotFound();

        var currentStep = claim.ApprovalSteps.OrderBy(x => x.StepOrder).FirstOrDefault(x => x.Decision == ApprovalDecision.Pending);
        if (currentStep is null) return BadRequest("No pending approval step.");
        if (currentStep.ApproverRole != user.Role && user.Role != UserRole.Admin) return Forbid();

        currentStep.Decision = request.Decision;
        currentStep.DecisionDate = DateTime.UtcNow;
        currentStep.ApproverUserId = user.Id;
        currentStep.Comment = request.Comment;

        if (request.Decision == ApprovalDecision.Rejected)
        {
            claim.Status = ClaimStatus.Rejected;
        }
        else if (request.Decision == ApprovalDecision.Returned)
        {
            claim.Status = ClaimStatus.ReturnedForCorrection;
        }
        else
        {
            claim.Status = currentStep.ApproverRole switch
            {
                UserRole.Manager => ClaimStatus.ManagerApproved,
                UserRole.Hr => ClaimStatus.HrApproved,
                UserRole.Finance => ClaimStatus.FinanceApproved,
                _ => claim.Status
            };
            if (currentStep.ApproverRole == UserRole.Finance)
            {
                claim.ApprovedAt = DateTime.UtcNow;
            }
        }
        await db.SaveChangesAsync();
        return Ok(claim);
    }

    [HttpPost("{id:guid}/paid")]
    public async Task<IActionResult> MarkPaid(Guid id)
    {
        var user = await currentUser.GetAsync();
        if (user.Role is not (UserRole.Finance or UserRole.Admin)) return Forbid();
        var claim = await db.Claims.FirstOrDefaultAsync(x => x.Id == id);
        if (claim is null) return NotFound();
        claim.Status = ClaimStatus.Paid;
        claim.PaidAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(claim);
    }
}
