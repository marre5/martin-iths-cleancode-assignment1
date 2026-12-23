using CrmApp;

namespace CrmApp.Tests;

public class CustomerTests
{
    [Fact]
    public void Standard_customer_can_be_archived()
    {
        Assert.True(new Customer().CanBeArchived);
    }

    [Fact]
    public void Premium_customer_can_not_be_archived()
    {
        Assert.False(new PremiumCustomer().CanBeArchived);
    }
}