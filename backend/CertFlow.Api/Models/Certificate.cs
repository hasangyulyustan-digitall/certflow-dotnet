namespace CertFlow.Api.Models;

public class Certificate
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Vendor { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string? ExamCode { get; set; }
    public string? Description { get; set; }
    public string? OfficialUrl { get; set; }
    public decimal DefaultExamCost { get; set; }
    public string Currency { get; set; } = "EUR";
    public decimal BonusAmount { get; set; }
    public int? ValidityMonths { get; set; }
    public bool RequiresManagerApproval { get; set; } = true;
    public bool IsActive { get; set; } = true;
}
