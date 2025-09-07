using SupermarketCheckout.Domain.Models;
using SupermarketCheckout.Infrastructure.Repositories;
using SupermarketCheckout.Services;
using Xunit;

namespace SupermarketCheckout.Tests;

public class CheckoutServiceTests
{
    private CheckoutService CreateCheckout()
    {
        var rules = new List<PricingRule>
        {
            new PricingRule("A", 50, 3, 130),
            new PricingRule("B", 30, 2, 45),
            new PricingRule("C", 20,2,40),
            new PricingRule("D", 15)
        };
        return new CheckoutService(new PricingRuleRepository(rules));
    }

    [Fact]
    public void CalculatesSpecials()
    {
        var checkout = CreateCheckout();
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        Assert.Equal(130, checkout.GetTotalPrice());
    }

    [Fact]
    public void MixedItems()
    {
        var checkout = CreateCheckout();
        checkout.Scan("A");
        checkout.Scan("B");
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("B");
        Assert.Equal(175, checkout.GetTotalPrice());
    }
}