string text = "Hello world from C# extension";
Console.WriteLine(text.WordCount());

public static class StringExtensions
{
    public static int WordCount(this string s)
    {
        string[] words = s.Split(' ');

        return words.Length;
    }
}