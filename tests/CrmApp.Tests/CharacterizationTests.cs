using CrmApp;

namespace CrmApp.Tests;

public class PricingCharacterizationTests
{
    private readonly PriceCalculator _calc = new(new IPricingRule[]
    {
        new StandardPricing(), new PremiumPricing(), new VipPricing()
    });

    [Fact]
    public void Unknown_customer_type_is_priced_like_standard()
    {
        var customer = new Customer { Type = "Gold" };

        Assert.Equal(125, _calc.Calc(customer, 100));
    }

    [Fact]
    public void Negative_price_is_not_validated()
    {
        var customer = new Customer { Type = "Standard" };

        Assert.Equal(-125, _calc.Calc(customer, -100));
    }

    [Fact]
    public void Vip_discount_scales_with_price()
    {
        var customer = new Customer { Type = "VIP" };

        Assert.Equal(210, _calc.Calc(customer, 200));
    }
}

[Collection("Store")]
public class CrmServiceCharacterizationTests
{
    private readonly CustomerService _svc = new(new InMemoryCustomerRepository());

    public CrmServiceCharacterizationTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB" },
            new Customer { Id = 2, Name = "Johanna Tänkt", Email = "johanna@example.test", Company = "Tänkt Konsult" },
        };
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void Add_with_existing_email_throws()
    {
        var duplicate = new Customer { Name = "Kopia", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Add(duplicate));
    }

    [Fact]
    public void Update_with_empty_name_throws()
    {
        var changed = new Customer { Id = 1, Name = "", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Update(changed));
    }

    [Fact]
    public void Delete_removes_the_customer()
    {
        _svc.Delete(1);

        Assert.Null(_svc.GetById(1));
    }

    [Fact]
    public void Archive_sets_status_to_arkiverad()
    {
        _svc.Archive(1);

        Assert.Equal("Arkiverad", _svc.GetById(1)!.Status);
    }

    [Fact]
    public void Search_matches_part_of_name()
    {
        var result = _svc.Search("anna");

        Assert.Contains(result, c => c.Name == "Johanna Tänkt");
    }
}