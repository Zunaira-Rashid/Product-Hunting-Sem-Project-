# DSA Engine (Module 2, C#)

Part of the project **Data-Driven Product Hunting and Market Intelligence**.
This engine loads the cleaned product data and answers fast queries using our own data structures.

## How to run
```
cd dsa-engine/DsaEngine
dotnet run            # demo of the 5 engine methods
dotnet run -- test    # runs all tests
```
Data file: `engine_products.csv` (id, name, category, price, rating, rating_count, supplier_cost, shipping_cost, ad_cost, return_rate, score).
The `score` column is a placeholder until the team fixes the final Winning Product Score formula.

## Data structures used
| Method in `ProductEngine` | Data structure | File | Time |
|---|---|---|---|
| `GetById(id)` | Hash table (chaining) | `MyHashTable.cs` | O(1) average |
| `Ranked(n)` | Merge sort | `MergeSorter.cs` | O(n log n) |
| `TopN(n, by)` | Max-heap | `MyMaxHeap.cs` | O(log n) per insert/extract |
| `SearchByPrice(min, max)` | AVL tree | `MyAvlTree.cs` | O(log n + k) |
| `Related(id)` | Graph + BFS (DFS also available) | `RelatedGraph.cs` | O(V + E) |

## Other files
- `Product.cs`: one product row (Profit = price - supplier - shipping - ad cost)
- `CsvLoader.cs`: reads the CSV into a list
- `ProductEngine.cs`: joins everything; the API (Member 3) calls only this class
- `Tests.cs`: 20 simple tests, no extra packages

## For the API (Member 3)
```csharp
var engine = new ProductEngine("engine_products.csv");
engine.GetById("B09GFPVD9Y");
engine.TopN(10, "score");          // "score", "profit", "rating" or "price"
engine.SearchByPrice(100, 300);
engine.Related("B09GFPVD9Y");
```
