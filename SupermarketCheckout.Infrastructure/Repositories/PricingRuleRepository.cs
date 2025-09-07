using SupermarketCheckout.Domain.Models;
using SupermarketCheckout.Infrastructure.Interfaces;

namespace SupermarketCheckout.Infrastructure.Repositories;

public class PricingRuleRepository(IEnumerable<PricingRule> rules) : IPricingRuleRepository
{
    private readonly List<PricingRule> _rules = rules.ToList();

    public PricingRule? GetRule(string sku) =>
        _rules.FirstOrDefault(r => r.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
}