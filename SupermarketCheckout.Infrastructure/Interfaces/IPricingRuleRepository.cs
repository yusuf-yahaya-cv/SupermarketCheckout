using SupermarketCheckout.Domain.Models;

namespace SupermarketCheckout.Infrastructure.Interfaces;

public interface IPricingRuleRepository
{
    PricingRule? GetRule(string sku);
}