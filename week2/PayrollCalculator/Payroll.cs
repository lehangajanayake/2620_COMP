public class Payroll
{
    private double hours { get; set; }
    private decimal rate { get; set; }
    private decimal taxRate { get; set; }

    public Payroll(double hours, decimal rate, decimal taxRate)
    {
        this.hours = hours;
        this.rate = rate;
        this.taxRate = taxRate;

    }

    public double CalculateNetPay()
    {

        return rate * (1 - taxRate) * hours;
    }

    private void ChangeTaxRate()
    {
        return;

    }

}