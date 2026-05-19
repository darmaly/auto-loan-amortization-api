namespace LoanEngine.Core.Entities;

/// <summary>
/// Origination record for a subprime auto loan. POCO with no EF Core or DataAnnotations
/// attributes — schema configuration lives in the DbContext Fluent API; request-shape
/// validation lives on DTOs at the API boundary.
/// </summary>
public class Loan
{
    public Guid Id { get; set; }

    public decimal Principal { get; set; }

    public decimal AnnualPercentageRate { get; set; }

    public int TermMonths { get; set; }

    public DateOnly OriginationDate { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
