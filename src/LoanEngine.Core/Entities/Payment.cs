namespace LoanEngine.Core.Entities;

/// <summary>
/// Payment applied against a <see cref="Loan"/>. POCO with no EF Core or DataAnnotations
/// attributes. The shape (raw <see cref="Amount"/> + free-form <see cref="Notes"/>) is
/// intentional: it supports future early-payoff and extra-principal allocation features
/// without requiring a breaking schema change.
/// </summary>
public class Payment
{
    public Guid Id { get; set; }

    public Guid LoanId { get; set; }

    public Loan? Loan { get; set; }

    public decimal Amount { get; set; }

    public DateOnly PaymentDate { get; set; }

    public string? Notes { get; set; }
}
