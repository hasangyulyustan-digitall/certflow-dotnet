namespace CertFlow.Api.Models;

public class ApprovalStep
{
    public Guid Id { get; set; }
    public Guid ClaimId { get; set; }
    public Claim Claim { get; set; } = default!;
    public int StepOrder { get; set; }
    public UserRole ApproverRole { get; set; }
    public Guid? ApproverUserId { get; set; }
    public ApprovalDecision Decision { get; set; } = ApprovalDecision.Pending;
    public DateTime? DecisionDate { get; set; }
    public string? Comment { get; set; }
}
