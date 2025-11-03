
namespace MortgageService.Domain.Entities;

public class MortgageApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ApplicantFullName { get; set; } = default!;
    public decimal IncomeAnnual { get; set; }
    public decimal PropertyValue { get; set; }
    public decimal DownPayment { get; set; }
    public int TermYears { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
    public MortgageApplicationStatus Status { get; set; } = MortgageApplicationStatus.Submitted;
}

public enum MortgageApplicationStatus
{
    Submitted = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3
}
