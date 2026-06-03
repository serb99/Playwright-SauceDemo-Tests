public static class SortingHelper
{
    public static bool IsAscending(IEnumerable<string> items)
       => items.SequenceEqual(items.OrderBy(x => x));
    
    public static bool IsDecending(IEnumerable<string> items)
       => items.SequenceEqual(items.OrderByDescending(x => x));
    
    public static bool IsAscending(IEnumerable<double> items)
       => items.SequenceEqual(items.OrderBy(x => x));

    public static bool IsDecending(IEnumerable<double> items)
       => items.SequenceEqual(items.OrderByDescending(x => x));
}