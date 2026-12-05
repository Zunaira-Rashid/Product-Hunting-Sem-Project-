// ProductEngine joins all our data structures. Member 3 (API) only needs THIS class.
public class ProductEngine
{
    List<Product> all;
    MyHashTable table = new MyHashTable();      // find by id
    MyAvlTree priceTree = new MyAvlTree();      // price range search
    RelatedGraph graph;                         // related products
    List<Product> rankedByScore;                // full ranking (merge sort)

    public int Count => all.Count;

    public ProductEngine(string csvPath) : this(CsvLoader.Load(csvPath)) { }

    public ProductEngine(List<Product> products)
    {
        all = products;
        foreach (var p in all) { table.Add(p); priceTree.Insert(p); }
        graph = RelatedGraph.Build(all);
        rankedByScore = MergeSorter.SortDescending(all, x => x.Score);
    }

    // 1) Find one product by id (hash table)
    public Product? GetById(string id) => table.Get(id);

    // 2) Top N products by "score", "profit", "rating" or "price" (heap)
    public List<Product> TopN(int n, string by = "score") => MyMaxHeap.TopN(all, n, Selector(by));

    // 3) Products with min <= price <= max (AVL tree)
    public List<Product> SearchByPrice(double min, double max) => priceTree.RangeSearch(min, max);

    // 4) Related products of one product (graph + BFS)
    public List<Product> Related(string id, int depth = 2, int max = 10)
    {
        var result = new List<Product>();
        foreach (var rid in graph.Bfs(id, depth))
        {
            var p = table.Get(rid);
            if (p != null) result.Add(p);
            if (result.Count == max) break;
        }
        return result;
    }

    // 5) First n products of the full ranking (merge sort result, built once)
    public List<Product> Ranked(int n) => rankedByScore.Take(n).ToList();

    static Func<Product, double> Selector(string by)
    {
        by = by.ToLower();
        if (by == "profit") return x => x.Profit;
        if (by == "rating") return x => x.Rating;
        if (by == "price") return x => x.Price;
        return x => x.Score;
    }
}
