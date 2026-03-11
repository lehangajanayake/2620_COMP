namespace PayrollCalculator;

public class Payroll
{
    private double hours { get; set; }
    private decimal rate { get; set; }
    private decimal taxRate { get; set; }

    public Payroll(double hours, decimal rate, decimal taxRate)
    {
        if (hours < 0 || rate < 0 || taxRate < 0)
        {
            throw new ArgumentException("Hours, rate, and tax rate must be non-negative.");
        }
        this.hours = hours;
        this.rate = rate;
        this.taxRate = taxRate;

    }

    public double CalculateNetPay()
    {
        return (double)rate * (1 - (double)taxRate) * hours;
    }

    private void ChangeTaxRate(decimal newTaxRate)
    {
        if (newTaxRate < 0)
        {
            throw new ArgumentException("Tax rate must be non-negative.");
        }
        this.taxRate = newTaxRate;
    }

}