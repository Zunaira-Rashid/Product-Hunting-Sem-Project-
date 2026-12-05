// Graph of related products. Each product is a node. An edge means "these two are related".
// We store it as an adjacency list: for every product id, a list of its neighbour ids.
public class RelatedGraph
{
    Dictionary<string, List<string>> adj = new Dictionary<string, List<string>>();
    public int NodeCount => adj.Count;
    public int EdgeCount { get; private set; }

    public void AddNode(string id) { if (!adj.ContainsKey(id)) adj[id] = new List<string>(); }

    // Undirected edge: a is related to b AND b is related to a
    public void AddEdge(string a, string b)
    {
        if (a == b) return;
        AddNode(a); AddNode(b);
        if (adj[a].Contains(b)) return;                  // edge already exists
        adj[a].Add(b); adj[b].Add(a);
        EdgeCount++;
    }

    // BFS (Breadth-First Search): visit neighbours level by level using a QUEUE.
    // Level 1 = direct neighbours, level 2 = neighbours of neighbours...  Time O(V + E)
    public List<string> Bfs(string start, int maxDepth)
    {
        var result = new List<string>();
        if (!adj.ContainsKey(start)) return result;
        var visited = new HashSet<string> { start };
        var queue = new Queue<(string id, int depth)>();
        queue.Enqueue((start, 0));
        while (queue.Count > 0)
        {
            var (id, depth) = queue.Dequeue();
            if (depth == maxDepth) continue;
            foreach (var nb in adj[id])
                if (visited.Add(nb)) { result.Add(nb); queue.Enqueue((nb, depth + 1)); }
        }
        return result;
    }

    // DFS (Depth-First Search): go as deep as possible first using a STACK.  Time O(V + E)
    public List<string> Dfs(string start, int maxCount)
    {
        var result = new List<string>();
        if (!adj.ContainsKey(start)) return result;
        var visited = new HashSet<string>();
        var stack = new Stack<string>();
        stack.Push(start);
        while (stack.Count > 0 && result.Count < maxCount)
        {
            var id = stack.Pop();
            if (!visited.Add(id)) continue;
            if (id != start) result.Add(id);
            foreach (var nb in adj[id])
                if (!visited.Contains(nb)) stack.Push(nb);
        }
        return result;
    }

    // Build the graph: inside each category, sort by price and connect every product
    // to the next k products with a similar price.
    public static RelatedGraph Build(List<Product> products, int k = 3)
    {
        var g = new RelatedGraph();
        var byCategory = new Dictionary<string, List<Product>>();
        foreach (var p in products)
        {
            g.AddNode(p.Id);
            if (!byCategory.ContainsKey(p.Category)) byCategory[p.Category] = new List<Product>();
            byCategory[p.Category].Add(p);
        }
        foreach (var group in byCategory.Values)
        {
            var sorted = MergeSorter.SortDescending(group, x => x.Price);   // our own merge sort
            for (int i = 0; i < sorted.Count; i++)
                for (int j = i + 1; j <= i + k && j < sorted.Count; j++)
                    g.AddEdge(sorted[i].Id, sorted[j].Id);
        }
        return g;
    }
}
