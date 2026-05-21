using CertFlow.Api.Models;

namespace CertFlow.Api.DTOs;

public record AssignCertificateRequest(Guid CertificateId, DateOnly? TargetDate);
public record CreateClaimRequest(Guid EmployeeCertificationId, ClaimType ClaimType, decimal Amount, string Currency, DateOnly PaymentDate, string? Description);
public record ApprovalRequest(ApprovalDecision Decision, string? Comment);
public record MarkCertificationPassedRequest(DateOnly CompletedAt, string? CertificateEvidenceNote);
public record CreateCertificateRequest(string Name, string Vendor, string Category, string Level, string? ExamCode, decimal DefaultExamCost, string Currency, decimal BonusAmount, int? ValidityMonths, bool RequiresManagerApproval, string? OfficialUrl, string? Description);
public record RegisterRequest(string Email, string Password, string FullName, string? Department);
public record LoginRequest(string Email, string Password);
