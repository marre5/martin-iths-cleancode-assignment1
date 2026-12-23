namespace CrmApp;

public interface IPricingRule
{
    string CustomerType { get; }
    double Apply(double price);
}

public static class Vat
{
    public const double Multiplier = 1.25;
}

public class StandardPricing : IPricingRule
{
    public string CustomerType => "Standard";

    public double Apply(double price) => price * Vat.Multiplier;
}

public class PremiumPricing : IPricingRule
{
    public string CustomerType => "Premium";

    public double Apply(double price) => (price - price * 0.1) * Vat.Multiplier;
}

public class VipPricing : IPricingRule
{
    public string CustomerType => "VIP";

    public double Apply(double price) => price * Vat.Multiplier - price * 0.2;
}

public interface IPriceCalculator
{
    double Calc(Customer customer, double price);
}

public class PriceCalculator : IPriceCalculator
{
    private readonly IEnumerable<IPricingRule> _rules;
    private readonly IPricingRule _fallback = new StandardPricing();

    public PriceCalculator(IEnumerable<IPricingRule> rules)
    {
        _rules = rules;
    }

    public double Calc(Customer customer, double price)
    {
        var rule = _rules.FirstOrDefault(r => r.CustomerType == customer.Type) ?? _fallback;
        return rule.Apply(price);
    }
}
