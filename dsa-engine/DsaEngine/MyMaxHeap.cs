// Max-heap: the product with the BIGGEST key (score, profit...) is always at the top (index 0).
// The heap is stored in a list. For the item at index i:
//   parent = (i - 1) / 2,   left child = 2*i + 1,   right child = 2*i + 2
public class MyMaxHeap
{
    List<Product> data = new List<Product>();
    Func<Product, double> key;                 // tells the heap what to compare (e.g. x => x.Score)

    public MyMaxHeap(Func<Product, double> keySelector) { key = keySelector; }
    public int Count => data.Count;

    // Insert: put the item at the end, then move it UP while it is bigger than its parent. O(log n)
    public void Insert(Product p)
    {
        data.Add(p);
        int i = data.Count - 1;
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (key(data[i]) <= key(data[parent])) break;   // in the right place
            Swap(i, parent);
            i = parent;
        }
    }

    // ExtractMax: remove the top item. Move the last item to the top, then push it DOWN. O(log n)
    public Product? ExtractMax()
    {
        if (data.Count == 0) return null;
        Product top = data[0];
        data[0] = data[data.Count - 1];
        data.RemoveAt(data.Count - 1);
        SiftDown(0);
        return top;
    }

    // Push the item at index i down until both children are smaller
    void SiftDown(int i)
    {
        while (true)
        {
            int left = 2 * i + 1, right = 2 * i + 2, biggest = i;
            if (left < data.Count && key(data[left]) > key(data[biggest])) biggest = left;
            if (right < data.Count && key(data[right]) > key(data[biggest])) biggest = right;
            if (biggest == i) break;                          // heap rule is correct again
            Swap(i, biggest);
            i = biggest;
        }
    }

    void Swap(int a, int b) { var t = data[a]; data[a] = data[b]; data[b] = t; }

    // Top-N: put all products in a heap, then take out the biggest N times
    public static List<Product> TopN(List<Product> all, int n, Func<Product, double> key)
    {
        var heap = new MyMaxHeap(key);
        foreach (var p in all) heap.Insert(p);
        var result = new List<Product>();
        for (int i = 0; i < n && heap.Count > 0; i++) result.Add(heap.ExtractMax()!);
        return result;
    }
}
