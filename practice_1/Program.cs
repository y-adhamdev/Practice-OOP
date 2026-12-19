class ShippingCalculator
{
    public decimal Calculate(decimal weight, string shippingType)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);
        if (string.IsNullOrWhiteSpace(shippingType))
        {
            throw new ArgumentException("Shipping type cannot be empty", nameof(shippingType));
        }
        shippingType = shippingType.Trim();

        if(shippingType == "Standard")
        {
            return weight * 5000m;
        }
        if(shippingType == "Express")
        {
            return weight *  10000m;
        }
        if(shippingType == "International")
        {
            return weight * 20000m + 50000;
        }
        if(shippingType == "SameDay")
        {
            return weight * 15000m + 25000;
        }
        if(shippingType == "Economy")
        {
            return weight * 3_000;
        }

        throw new ArgumentException("Shipping type was not found!", nameof(shippingType));
    }
}


class Program
{
    static void Main()
    {
        var cargo1 = new ShippingCalculator();
        System.Console.WriteLine(cargo1.Calculate(5, "Standard"));
    }
}