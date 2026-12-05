// Simple tests (no extra packages needed). Run with:  dotnet run -- test
public static class Tests
{
    static int passed, failed;

    static void Check(string name, bool ok)
    {
        Console.WriteLine($"{(ok ? "PASS" : "FAIL")} - {name}");
        if (ok) passed++; else failed++;
    }

    static Product P(string id, double price, double score, string cat = "A") =>
        new Product { Id = id, Name = "Item " + id, Category = cat, Price = price, Score = score, Rating = 4, SupplierCost = price * 0.5 };

    public static void RunAll(string csvPath)
    {
        // ---- Hash table ----
        var t = new MyHashTable();
        t.Add(P("a", 10, 1)); t.Add(P("b", 20, 2)); t.Add(P("a", 11, 3));
        Check("Hash: finds existing id", t.Get("b")?.Price == 20);
        Check("Hash: missing id gives null", t.Get("zzz") == null);
        Check("Hash: same id updates, count stays 2", t.Count == 2 && t.Get("a")?.Price == 11);
        var big = new MyHashTable();
        for (int i = 0; i < 5000; i++) big.Add(P("ID" + i, i, i));      // 5000 > 2003 buckets, so collisions happen
        bool allFound = true;
        for (int i = 0; i < 5000; i++) if (big.Get("ID" + i)?.Price != i) allFound = false;
        Check("Hash: 5000 products with collisions all found", allFound && big.Count == 5000);

        // ---- Merge sort ----
        var list = new List<Product> { P("1", 5, 3), P("2", 5, 8), P("3", 5, 5), P("4", 5, 1) };
        var sorted = MergeSorter.SortDescending(list, x => x.Score);
        Check("MergeSort: order is 8,5,3,1", string.Join(",", sorted.Select(x => x.Score)) == "8,5,3,1");
        Check("MergeSort: empty list works", MergeSorter.SortDescending(new List<Product>(), x => x.Score).Count == 0);

        // ---- Heap ----
        var top2 = MyMaxHeap.TopN(list, 2, x => x.Score);
        Check("Heap: top 2 are 8 and 5", top2.Count == 2 && top2[0].Score == 8 && top2[1].Score == 5);
        Check("Heap: asking more than available is safe", MyMaxHeap.TopN(list, 99, x => x.Score).Count == 4);

        // ---- AVL tree ----
        var avl = new MyAvlTree();
        for (int i = 1; i <= 1000; i++) avl.Insert(P("p" + i, i, i));    // worst case for a plain BST
        Check("AVL: stays balanced (height <= 14 for 1000 items)", avl.Height <= 14);
        var rnd = new Random(1);
        var data = new List<Product>();
        var avl2 = new MyAvlTree();
        for (int i = 0; i < 500; i++) { var p = P("r" + i, Math.Round(rnd.NextDouble() * 1000, 0), i); data.Add(p); avl2.Insert(p); }
        int expected = data.Count(x => x.Price >= 200 && x.Price <= 400);
        var found = avl2.RangeSearch(200, 400);
        Check("AVL: range search matches brute force", found.Count == expected && found.All(x => x.Price >= 200 && x.Price <= 400));
        Check("AVL: results are in increasing price order", found.Zip(found.Skip(1), (a, b) => a.Price <= b.Price).All(x => x));

        // ---- Graph ----
        var g = new RelatedGraph();
        g.AddEdge("a", "b"); g.AddEdge("b", "c"); g.AddEdge("c", "d");
        Check("Graph BFS depth 1 from a = b", string.Join(",", g.Bfs("a", 1)) == "b");
        Check("Graph BFS depth 2 from a = b,c", string.Join(",", g.Bfs("a", 2)) == "b,c");
        Check("Graph DFS from a = b,c,d", string.Join(",", g.Dfs("a", 10)) == "b,c,d");
        Check("Graph unknown start gives empty list", g.Bfs("zzz", 2).Count == 0);

        // ---- Whole engine on the real dataset ----
        var engine = new ProductEngine(csvPath);
        var first = engine.Ranked(1)[0];
        Check("Engine: loaded products", engine.Count > 1000);
        Check("Engine: GetById works", engine.GetById(first.Id)?.Name == first.Name);
        Check("Engine: heap top 5 = merge sort top 5",
            engine.TopN(5).Select(x => x.Score).SequenceEqual(engine.Ranked(5).Select(x => x.Score)));
        var inRange = engine.SearchByPrice(500, 1500);
        Check("Engine: price search all inside range", inRange.Count > 0 && inRange.All(x => x.Price >= 500 && x.Price <= 1500));
        var related = engine.Related(first.Id);
        Check("Engine: related excludes the product itself", related.Count > 0 && related.All(x => x.Id != first.Id));

        Console.WriteLine($"\nResult: {passed} passed, {failed} failed");
    }
}
