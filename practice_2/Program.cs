abstract class Shipping:IShippingMethod
{
    protected readonly decimal Weight;
    protected Shipping(decimal weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);
        Weight = weight;
    }   
    public abstract decimal CalculateCost();
}

class StandardShipping(decimal weight):Shipping(weight)
{
    public override decimal CalculateCost()
    {
        return Weight * 5000m;
    }
}

class ExpressShipping(decimal weight):Shipping(weight)
{
    public override decimal CalculateCost()
    {
        return Weight * 10000m;
    }
}
class International(decimal weight):Shipping(weight)
{
    public override decimal CalculateCost()
    {
        return Weight * 20000m + 50000;
    }
}

class SameDayShipping(decimal weight):Shipping(weight)
{
    public override decimal CalculateCost()
    {
        return Weight * 15000m + 25000;
    }
}

class EconomyShipping(decimal weight):Shipping(weight)
{
    public override decimal CalculateCost()
    {
        return Weight * 3000m;
    }
}

class Program
{
    static void Main()
    {
        IShippingMethod standard = new StandardShipping(5);
        IShippingMethod express = new ExpressShipping(5);
        IShippingMethod international = new International(5);
        IShippingMethod sameday = new SameDayShipping(5);
        IShippingMethod economy = new EconomyShipping(5);

        ShippingCalculator calculator = new();

        List<IShippingMethod> shippingMethods =
        [
            standard, express, international, sameday, economy
        ];

        foreach(Shipping shipping in shippingMethods)
        {
            System.Console.WriteLine($"Result: {calculator.Calculate(shipping)}");
        }
        
    }
}