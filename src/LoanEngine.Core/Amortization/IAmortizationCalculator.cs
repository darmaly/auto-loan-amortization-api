namespace LoanEngine.Core.Amortization;

/// <summary>
/// Computes the full amortization schedule for the given origination terms. The
/// calculator does NOT persist anything; the schedule is deterministic from its
/// inputs (SCHED-03).
/// </summary>
public interface IAmortizationCalculator
{
    AmortizationSchedule Calculate(decimal principal, decimal annualPercentageRate, int termMonths, DateOnly originationDate);
}
