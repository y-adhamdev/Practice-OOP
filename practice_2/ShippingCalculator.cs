class ShippingCalculator
{
    public decimal Calculate(IShippingMethod shippingMethod)
    {
        ArgumentNullException.ThrowIfNull(shippingMethod);
        return shippingMethod.CalculateCost();
    }
}