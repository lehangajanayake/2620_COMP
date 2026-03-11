
using System.Diagnostics;
namespace PayrollCalculator;

public class Program
{
    static void Main()
    {
        Console.WriteLine("************PAYROLL CALC***************");
        double hours;
        decimal rate, taxRate;

        Console.Write("Whats the hourly rate? ");
        rate = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Whats the number of hours? ");
        hours = Convert.ToDouble(Console.ReadLine());

        Console.Write("Whats the tax rate? ");
        taxRate = Convert.ToDecimal(Console.ReadLine());

        var pay = new Payroll(hours, rate, taxRate);

    }
}