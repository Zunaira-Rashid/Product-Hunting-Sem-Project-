var path = Path.Combine(AppContext.BaseDirectory, "../../../engine_products.csv");
var products = CsvLoader.Load(path);
Console.WriteLine($"Loaded {products.Count} products\n");

// 1) Hash table test: find a product by id
var table = new MyHashTable();
foreach (var p in products) table.Add(p);
Console.WriteLine($"Hash table holds {table.Count} products");
var found = table.Get(products[0].Id);
Console.WriteLine($"Search {products[0].Id}: {found?.Name}");
Console.WriteLine($"Search FAKE123: {(table.Get("FAKE123") == null ? "not found" : "found")}\n");

// 2) Merge sort test: top 5 by score, top 3 by profit
var sortedTop5 = MergeSorter.SortDescending(products, x => x.Score).Take(5).ToList();
Console.WriteLine("Merge sort - top 5 by score:");
foreach (var p in sortedTop5)
    Console.WriteLine($"  {p.Score,6:F2} | {p.Id} | {p.Name}");
Console.WriteLine("\nMerge sort - top 3 by profit:");
foreach (var p in MergeSorter.SortDescending(products, x => x.Profit).Take(3))
    Console.WriteLine($"  {p.Profit,8:F1} | {p.Id} | {p.Name}");

// 3) Heap test: top 10 by score
var heapTop10 = MyMaxHeap.TopN(products, 10, x => x.Score);
Console.WriteLine("\nHeap - top 10 by score:");
foreach (var p in heapTop10)
    Console.WriteLine($"  {p.Score,6:F2} | {p.Id} | {p.Name}");

// Check: heap and merge sort must give the same top 5 scores
bool same = heapTop10.Take(5).Select(x => x.Score).SequenceEqual(sortedTop5.Select(x => x.Score));
Console.WriteLine($"\nHeap top 5 matches merge sort top 5: {same}");
