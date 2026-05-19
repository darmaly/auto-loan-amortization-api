namespace LoanEngine.Core.Amortization;

/// <summary>
/// One month of an amortization schedule. Six fields per SCHED-02: payment number,
/// due date, scheduled payment, interest portion, principal portion, remaining balance.
/// </summary>
public sealed record AmortizationScheduleRow(
    int PaymentNumber,
    DateOnly DueDate,
    decimal ScheduledPayment,
    decimal InterestPortion,
    decimal PrincipalPortion,
    decimal RemainingBalance);
