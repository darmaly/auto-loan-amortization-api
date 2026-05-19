namespace LoanEngine.Core.Amortization;

/// <summary>
/// Monthly payment: M = P × (r × (1+r)^n) / ((1+r)^n − 1)
/// where r = APR / 12 and n = term in months.
/// Zero-APR defensive path: M = P / n (the API boundary rejects APR=0
/// in Phase 5; this branch exists so the Core API is total over its
/// declared domain).
/// Per month: interest = balance × r; principal = M − interest;
/// newBalance = oldBalance − principal.
/// Total interest = sum of scheduled interest portions over the life of the loan.
/// </summary>
public sealed class AmortizationCalculator : IAmortizationCalculator
{
    public AmortizationSchedule Calculate(decimal principal, decimal annualPercentageRate, int termMonths, DateOnly originationDate)
    {
        if (principal <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(principal), principal, "Principal must be greater than zero.");
        }

        if (termMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(termMonths), termMonths, "Term in months must be greater than zero.");
        }

        if (annualPercentageRate < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(annualPercentageRate), annualPercentageRate, "Annual percentage rate must be greater than or equal to zero.");
        }

        decimal r = annualPercentageRate / 12m;
        decimal monthlyPayment;

        if (annualPercentageRate == 0m)
        {
            monthlyPayment = principal / termMonths;
        }
        else
        {
            decimal onePlusRPowN = (decimal)Math.Pow((double)(1m + r), termMonths);
            monthlyPayment = principal * (r * onePlusRPowN) / (onePlusRPowN - 1m);
        }

        var rows = new List<AmortizationScheduleRow>(termMonths);
        decimal balance = principal;

        for (int i = 1; i <= termMonths; i++)
        {
            decimal interest = balance * r;
            decimal principalPortion = monthlyPayment - interest;
            decimal scheduledPayment = monthlyPayment;
            decimal newBalance = balance - principalPortion;

            if (i == termMonths)
            {
                principalPortion = balance;
                scheduledPayment = principalPortion + interest;
                newBalance = 0m;
            }

            DateOnly dueDate = originationDate.AddMonths(i);
            rows.Add(new AmortizationScheduleRow(i, dueDate, scheduledPayment, interest, principalPortion, newBalance));

            balance = newBalance;
        }

        decimal totalInterest = rows.Sum(row => row.InterestPortion);

        return new AmortizationSchedule(monthlyPayment, totalInterest, rows.AsReadOnly());
    }
}
