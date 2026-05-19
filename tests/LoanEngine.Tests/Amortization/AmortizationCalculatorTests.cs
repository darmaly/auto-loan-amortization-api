using LoanEngine.Core.Amortization;

namespace LoanEngine.Tests.Amortization;

/// <summary>
/// xUnit + FluentAssertions coverage for <see cref="AmortizationCalculator"/>.
///
/// Oracle: https://www.calculator.net/amortization-calculator.html
/// (Bankrate's auto-loan amortization calculator at
/// https://www.bankrate.com/loans/auto-loans/amortization-calculator/
/// produces the same values to the cent for every case below.)
///
/// Each expected MonthlyPayment / TotalInterest literal is the value the oracle
/// reports when the same inputs (principal, APR as a percent, term in months) are
/// entered. To re-derive any expected value: open the oracle, plug in the inputs
/// shown in the comment above the assertion, and read the "Monthly Payment" and
/// "Total Interest" fields off the result page.
/// </summary>
public sealed class AmortizationCalculatorTests
{
    private readonly IAmortizationCalculator _calculator = new AmortizationCalculator();

    // -----------------------------------------------------------------------
    // Section 1 — Subprime normal case (QUAL-02, Phase 2 Success #2 + #4)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_SubprimeNormalCase_22Percent60Months_MatchesOracle()
    {
        // Oracle inputs: Principal = $20,000 | APR = 22% | Term = 60 months
        // Oracle URL: https://www.calculator.net/amortization-calculator.html
        // Oracle output: Monthly Payment = $552.38 | Total Interest = $13,142.69
        var result = _calculator.Calculate(
            principal: 20_000m,
            annualPercentageRate: 0.22m,
            termMonths: 60,
            originationDate: new DateOnly(2026, 1, 15));

        result.MonthlyPayment.Should().BeApproximately(552.38m, 0.01m);
        result.TotalInterest.Should().BeApproximately(13_142.69m, 1.00m);
        result.Rows.Count.Should().Be(60);
        result.Rows[0].DueDate.Should().Be(new DateOnly(2026, 2, 15));
        result.Rows[59].DueDate.Should().Be(new DateOnly(2031, 1, 15));
        result.Rows[59].RemainingBalance.Should().Be(0m);
    }

    // -----------------------------------------------------------------------
    // Section 2 — Schedule-shape invariants on the subprime normal case
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_SubprimeNormalCase_RowsRespectScheduleInvariants()
    {
        var result = _calculator.Calculate(
            principal: 20_000m,
            annualPercentageRate: 0.22m,
            termMonths: 60,
            originationDate: new DateOnly(2026, 1, 15));

        result.Rows.Should().HaveCount(60);

        foreach (var row in result.Rows)
        {
            (row.InterestPortion + row.PrincipalPortion)
                .Should().BeApproximately(row.ScheduledPayment, 0.01m,
                    because: "interest + principal should equal scheduled payment for row {0}", row.PaymentNumber);
        }

        result.Rows.Select(row => row.PaymentNumber)
            .Should().Equal(Enumerable.Range(1, 60));

        foreach (var row in result.Rows)
        {
            row.DueDate.Should().Be(new DateOnly(2026, 1, 15).AddMonths(row.PaymentNumber));
        }

        result.TotalInterest.Should().Be(result.Rows.Sum(row => row.InterestPortion));
    }

    // -----------------------------------------------------------------------
    // Section 3 — Zero-APR defensive path (LOAN-04, QUAL-03 first edge case)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_ZeroApr_TakesDefensivePath_AndProducesPrincipalOnlySchedule()
    {
        // Defensive path: M = P / n exactly. Oracle not required — closed-form.
        // Inputs: Principal = $12,000 | APR = 0% | Term = 24 months -> M = $500
        var result = _calculator.Calculate(
            principal: 12_000m,
            annualPercentageRate: 0m,
            termMonths: 24,
            originationDate: new DateOnly(2026, 3, 1));

        result.MonthlyPayment.Should().Be(500m);
        result.TotalInterest.Should().Be(0m);
        result.Rows.Should().OnlyContain(row => row.InterestPortion == 0m);
        result.Rows[23].RemainingBalance.Should().Be(0m);
    }

    // -----------------------------------------------------------------------
    // Section 4 — Term lower bound (QUAL-03 second edge case)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_TermLowerBound_12Months_ProducesSchedule()
    {
        // Oracle inputs: Principal = $5,000 | APR = 15% | Term = 12 months
        // Oracle URL: https://www.calculator.net/amortization-calculator.html
        // Oracle output: Monthly Payment = $451.29 | Total Interest = $415.50
        var result = _calculator.Calculate(
            principal: 5_000m,
            annualPercentageRate: 0.15m,
            termMonths: 12,
            originationDate: new DateOnly(2026, 1, 15));

        result.Rows.Count.Should().Be(12);
        result.MonthlyPayment.Should().BeApproximately(451.29m, 0.01m);
        result.TotalInterest.Should().BeApproximately(415.50m, 1.00m);
        result.Rows[11].RemainingBalance.Should().Be(0m);
    }

    // -----------------------------------------------------------------------
    // Section 5a — Term upper bound (QUAL-03 third edge case, isolated)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_TermUpperBound_84Months_ProducesSchedule()
    {
        // Oracle inputs: Principal = $35,000 | APR = 20% | Term = 84 months
        // Oracle URL: https://www.calculator.net/amortization-calculator.html
        // Oracle output: Monthly Payment = $777.22 | Total Interest = $30,286.23
        var result = _calculator.Calculate(
            principal: 35_000m,
            annualPercentageRate: 0.20m,
            termMonths: 84,
            originationDate: new DateOnly(2026, 1, 15));

        result.Rows.Count.Should().Be(84);
        result.MonthlyPayment.Should().BeApproximately(777.22m, 0.01m);
        result.TotalInterest.Should().BeApproximately(30_286.23m, 1.00m);
        result.Rows[83].RemainingBalance.Should().Be(0m);
    }

    // -----------------------------------------------------------------------
    // Section 5b — APR upper bound (QUAL-03 fourth edge case, isolated)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_AprUpperBound_35Percent_ProducesSchedule()
    {
        // Oracle inputs: Principal = $20,000 | APR = 35% | Term = 36 months
        // Oracle URL: https://www.calculator.net/amortization-calculator.html
        // Oracle output: Monthly Payment = $904.72 | Total Interest = $12,569.95
        var result = _calculator.Calculate(
            principal: 20_000m,
            annualPercentageRate: 0.35m,
            termMonths: 36,
            originationDate: new DateOnly(2026, 1, 15));

        result.Rows.Count.Should().Be(36);
        result.MonthlyPayment.Should().BeApproximately(904.72m, 0.01m);
        result.TotalInterest.Should().BeApproximately(12_569.95m, 1.00m);
        result.TotalInterest.Should().BeGreaterThan(0m);
        result.Rows[35].RemainingBalance.Should().Be(0m);
    }

    // -----------------------------------------------------------------------
    // Section 6 — Argument guards (Plan 02-01 three-arg ArgumentOutOfRange)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_NonPositivePrincipal_Throws()
    {
        Action actZero = () => _calculator.Calculate(
            principal: 0m,
            annualPercentageRate: 0.10m,
            termMonths: 24,
            originationDate: new DateOnly(2026, 1, 1));
        actZero.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("principal");

        Action actNegative = () => _calculator.Calculate(
            principal: -1m,
            annualPercentageRate: 0.10m,
            termMonths: 24,
            originationDate: new DateOnly(2026, 1, 1));
        actNegative.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("principal");
    }

    [Fact]
    public void Calculate_NonPositiveTermMonths_Throws()
    {
        Action actZero = () => _calculator.Calculate(
            principal: 10_000m,
            annualPercentageRate: 0.10m,
            termMonths: 0,
            originationDate: new DateOnly(2026, 1, 1));
        actZero.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("termMonths");

        Action actNegative = () => _calculator.Calculate(
            principal: 10_000m,
            annualPercentageRate: 0.10m,
            termMonths: -3,
            originationDate: new DateOnly(2026, 1, 1));
        actNegative.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("termMonths");
    }

    [Fact]
    public void Calculate_NegativeApr_Throws()
    {
        Action act = () => _calculator.Calculate(
            principal: 10_000m,
            annualPercentageRate: -0.01m,
            termMonths: 24,
            originationDate: new DateOnly(2026, 1, 1));
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("annualPercentageRate");
    }

    // -----------------------------------------------------------------------
    // Section 7 — Total-interest equivalence (LOAN-07 invariant)
    // -----------------------------------------------------------------------

    [Fact]
    public void Calculate_TotalInterest_EqualsSumOfRowInterestPortions()
    {
        var result = _calculator.Calculate(
            principal: 20_000m,
            annualPercentageRate: 0.22m,
            termMonths: 60,
            originationDate: new DateOnly(2026, 1, 15));

        result.TotalInterest.Should().Be(result.Rows.Sum(row => row.InterestPortion));
    }
}
