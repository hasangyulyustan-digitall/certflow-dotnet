namespace CertFlow.Api.Models;

public class EmployeeCertification
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public AppUser Employee { get; set; } = default!;
    public Guid CertificateId { get; set; }
    public Certificate Certificate { get; set; } = default!;
    public CertificationStatus Status { get; set; } = CertificationStatus.Planned;
    public DateOnly? TargetDate { get; set; }
    public DateOnly? CompletedAt { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public Guid? AssignedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
