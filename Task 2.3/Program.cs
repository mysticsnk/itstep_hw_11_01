using Task2._3.Utils;

List<int> emptyList = null;

Console.WriteLine("--- No error here: ---");
foreach (var num in emptyList.SafeEmpty())
{
    Console.WriteLine(num);
}

Console.WriteLine("--- Yes error here: ---");
foreach (var num in emptyList)
{
    Console.WriteLine(num);
}

