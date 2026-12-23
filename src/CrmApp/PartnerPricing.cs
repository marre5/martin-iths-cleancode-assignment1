namespace CrmApp;

public class PartnerPricing : IPricingRule
{
    public string CustomerType => "Partner";

    public double Apply(double price) => (price - price * 0.15) * Vat.Multiplier;
}