using SupermarketCheckout.Domain.Models;
using SupermarketCheckout.Infrastructure.Interfaces;
using SupermarketCheckout.Services.Interfaces;

namespace SupermarketCheckout.Services;

public class CheckoutService(IPricingRuleRepository ruleRepository) : ICheckout
{
    private readonly IPricingRuleRepository _ruleRepository = ruleRepository;
    private readonly List<string> _scanned = new();

    public void Scan(string item)
    {
        _scanned.Add(item);
    }
    
    public int GetTotalPrice()
    {
        int total = 0;

        // Group scanned items by SKU
        var grouped = _scanned.GroupBy(sku => sku);

        foreach (var group in grouped)
        {
            var rule = _ruleRepository.GetRule(group.Key);
            if (rule == null)
                throw new ArgumentException($"Unknown SKU: {group.Key}");

            total += CalculatePrice(rule, group.Count());
        }

        return total;
    }

    private int CalculatePrice(PricingRule rule, int quantity)
    {
        if (rule.SpecialQuantity.HasValue && rule.SpecialPrice.HasValue)
        {
            var bundles = quantity / rule.SpecialQuantity.Value;
            var remainder = quantity % rule.SpecialQuantity.Value;
            return bundles * rule.SpecialPrice.Value + remainder * rule.UnitPrice;
        }

        return quantity * rule.UnitPrice;
    }
}