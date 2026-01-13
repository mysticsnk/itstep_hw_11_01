namespace Task2._3.Utils;

public static class ListUtils
{
    public static IEnumerable<T>? SafeEmpty<T>(this IEnumerable<T>? source)
    {
        return source ?? Enumerable.Empty<T>();
    }
}