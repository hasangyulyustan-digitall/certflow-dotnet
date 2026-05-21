namespace CertFlow.Api.Models;

public enum UserRole { Employee, Manager, Hr, Finance, Admin }
public enum CertificationStatus { Planned, Assigned, InProgress, ExamScheduled, Passed, Failed, Expired, Cancelled }
public enum ClaimType { ExamFee, TrainingCourse, LearningMaterial, RenewalFee, Other }
public enum ClaimStatus { Draft, Submitted, ManagerApproved, HrApproved, FinanceApproved, ReturnedForCorrection, Rejected, Paid }
public enum EvidenceType { Invoice, Receipt, Certificate, ExamResult, PaymentProof, Other }
public enum ApprovalDecision { Pending, Approved, Rejected, Returned }
