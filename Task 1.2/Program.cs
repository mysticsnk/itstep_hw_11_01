int[] numbers = { 1, 5, 8, 12, 3, 20 };

int[] resultNumbers = numbers.Where(n => n > 5 && n % 2 == 0).ToArray();

foreach (int num in resultNumbers)
    Console.Write($"{num} ");