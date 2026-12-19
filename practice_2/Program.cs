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

class Program
{
    static void Main()
    {
        IShippingMethod standard = new StandardShipping(5);
        IShippingMethod express = new ExpressShipping(5);
        
        ShippingCalculator calculator = new();
        System.Console.WriteLine($"Result: {calculator.Calculate(standard)}");
        System.Console.WriteLine($"Result: {calculator.Calculate(express)}");
    }
}