using SupermarketCheckout.Infrastructure.Interfaces;
using SupermarketCheckout.Services.Interfaces;

namespace SupermarketCheckout.Services;

public class CheckoutService(IPricingRuleRepository ruleRepository) : ICheckout
{
    private readonly IPricingRuleRepository _ruleRepository = ruleRepository;
    private readonly List<string> _scanned = new();

    public void Scan(string item)
    {
    }

    public int GetTotalPrice()
    {
        return 0;
    }
}