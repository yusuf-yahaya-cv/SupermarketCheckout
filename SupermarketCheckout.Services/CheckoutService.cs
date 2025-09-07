using SupermarketCheckout.Domain.Interfaces;

namespace SupermarketCheckout.Services;

public class CheckoutService:ICheckout
{
    public void Scan(string item)
    {
    }

    public int GetTotalPrice()
    {
        return 0;
    }
}