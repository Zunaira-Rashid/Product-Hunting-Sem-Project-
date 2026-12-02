// Merge sort: sorts products from highest to lowest by any number (score, profit, rating...)
public static class MergeSorter
{
    // Time O(n log n). Uses extra memory O(n). Stable (equal items keep their order)
    public static List<Product> SortDescending(List<Product> list, Func<Product, double> key)
    {
        if (list.Count <= 1) return list;                       // base case
        int mid = list.Count / 2;
        var left  = SortDescending(list.GetRange(0, mid), key);                 // sort left half
        var right = SortDescending(list.GetRange(mid, list.Count - mid), key);  // sort right half
        return Merge(left, right, key);
    }

    // Merge two sorted lists into one sorted list
    static List<Product> Merge(List<Product> a, List<Product> b, Func<Product, double> key)
    {
        var result = new List<Product>(a.Count + b.Count);
        int i = 0, j = 0;
        while (i < a.Count && j < b.Count)
            result.Add(key(a[i]) >= key(b[j]) ? a[i++] : b[j++]);   // take the bigger front item
        while (i < a.Count) result.Add(a[i++]);
        while (j < b.Count) result.Add(b[j++]);
        return result;
    }
}
