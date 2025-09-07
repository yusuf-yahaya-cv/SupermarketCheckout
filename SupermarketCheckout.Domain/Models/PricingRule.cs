namespace SupermarketCheckout.Domain.Models;

public class PricingRule(string sku, int unitPrice, int? specialQuantity = null, int? specialPrice = null)
{
    public string Sku { get; } = sku;
    public int UnitPrice { get; } = unitPrice;
    public int? SpecialQuantity { get; } = specialQuantity;
    public int? SpecialPrice { get; } = specialPrice;
}