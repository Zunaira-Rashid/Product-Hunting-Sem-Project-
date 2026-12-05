var path = Path.Combine(AppContext.BaseDirectory, "../../../engine_products.csv");

// Run tests with:  dotnet run -- test
if (args.Contains("test")) { Tests.RunAll(path); return; }

var engine = new ProductEngine(path);
Console.WriteLine($"Engine ready with {engine.Count} products\n");

// 1) GetById (hash table)
var first = engine.Ranked(1)[0];
Console.WriteLine($"1) GetById({first.Id}) -> {engine.GetById(first.Id)?.Name}\n");

// 2) TopN (heap)
Console.WriteLine("2) Top 5 by score:");
foreach (var p in engine.TopN(5)) Console.WriteLine($"   {p.Score,6:F2} | {p.Name}");

// 3) SearchByPrice (AVL tree)
var cheap = engine.SearchByPrice(100, 300);
Console.WriteLine($"\n3) Products priced 100 to 300: {cheap.Count} found, first 3:");
foreach (var p in cheap.Take(3)) Console.WriteLine($"   {p.Price,7:F1} | {p.Name}");

// 4) Related (graph + BFS)
var rel = engine.Related(first.Id, 2, 5);
Console.WriteLine($"\n4) Related to \"{first.Name}\":");
foreach (var p in rel) Console.WriteLine($"   {p.Category} | {p.Price,7:F1} | {p.Name}");

// 5) Ranked (merge sort)
Console.WriteLine("\n5) Top 3 of the full ranking:");
foreach (var p in engine.Ranked(3)) Console.WriteLine($"   {p.Score,6:F2} | {p.Name}");
