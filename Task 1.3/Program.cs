decimal price = 100.5m;

var uah = price.ToUAH(41.5m);
Console.WriteLine(uah);

public static class IntExtension
{
    public static decimal ToUAH(this decimal amount, decimal rate)
    {
        return amount * rate;
    }
}