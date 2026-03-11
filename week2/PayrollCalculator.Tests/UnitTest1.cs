using System;
using Xunit;

namespace PayrollCalculator.Tests;

public class PayrollTest
{
    [Fact]
    public void TestNegativeHours()
    {

        Assert.Throws<ArgumentException>(() => new Payroll(-1, 20, Convert.ToDecimal(0.1)));

    }

    [Fact]
    public void TestNegativeRate()
    {

        Assert.Throws<ArgumentException>(() => new Payroll(10, -20, Convert.ToDecimal(0.1)));

    }

    [Fact]
    public void TestNegativeTaxRate()
    {

        Assert.Throws<ArgumentException>(() => new Payroll(10, 20, Convert.ToDecimal(-0.1)));

    }
}
