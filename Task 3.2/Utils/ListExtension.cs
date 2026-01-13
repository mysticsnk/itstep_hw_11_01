namespace Task_3._2.Utils;

public static class ListExtension
{
    public static IEnumerable<T> Page<T>(this IEnumerable<T> source, int pageNumber, int pageSize)
    {
        return source.Skip(pageSize * (pageNumber - 1)).Take(pageSize);
    }
}