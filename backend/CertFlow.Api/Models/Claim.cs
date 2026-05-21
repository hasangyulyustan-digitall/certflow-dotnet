namespace CertFlow.Api.Models;

public class Claim
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public AppUser Employee { get; set; } = default!;
    public Guid EmployeeCertificationId { get; set; }
    public EmployeeCertification EmployeeCertification { get; set; } = default!;
    public ClaimType ClaimType { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public DateOnly PaymentDate { get; set; }
    public string? Description { get; set; }
    public ClaimStatus Status { get; set; } = ClaimStatus.Draft;
    public DateTime SubmittedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public List<Evidence> Evidence { get; set; } = [];
    public List<ApprovalStep> ApprovalSteps { get; set; } = [];
}
