namespace LoanEngine.Core.Amortization;

/// <summary>
/// Full amortization schedule produced by <see cref="IAmortizationCalculator"/>: the
/// computed monthly payment, the total interest over the life of the loan, and the
/// per-month row list. The schedule is computed on demand and never persisted (SCHED-03).
/// </summary>
public sealed record AmortizationSchedule(
    decimal MonthlyPayment,
    decimal TotalInterest,
    IReadOnlyList<AmortizationScheduleRow> Rows);
