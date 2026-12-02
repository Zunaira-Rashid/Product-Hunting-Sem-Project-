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
Console.WriteLine("Top 5 by score:");
foreach (var p in MergeSorter.SortDescending(products, x => x.Score).Take(5))
    Console.WriteLine($"  {p.Score,6:F2} | {p.Id} | {p.Name}");
Console.WriteLine("\nTop 3 by profit:");
foreach (var p in MergeSorter.SortDescending(products, x => x.Profit).Take(3))
    Console.WriteLine($"  {p.Profit,8:F1} | {p.Id} | {p.Name}");
