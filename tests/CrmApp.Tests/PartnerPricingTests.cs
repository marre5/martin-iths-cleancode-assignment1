using CrmApp;

namespace CrmApp.Tests;

public class PartnerPricingTests
{
    [Fact]
    public void Partner_customer_gets_fifteen_percent_off_before_vat()
    {
        var calc = new PriceCalculator(new IPricingRule[] { new PartnerPricing() });
        var customer = new Customer { Type = "Partner" };

        Assert.Equal(106.25, calc.Calc(customer, 100));
    }
}