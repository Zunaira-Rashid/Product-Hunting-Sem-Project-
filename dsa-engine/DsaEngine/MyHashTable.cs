// Our own hash table (separate chaining). Key = product id, Value = Product.
public class MyHashTable
{
    class Node
    {
        public string Key; public Product Value; public Node? Next;
        public Node(string k, Product v) { Key = k; Value = v; }
    }

    Node?[] buckets = new Node?[2003];   // 2003 is a prime number: spreads keys evenly
    public int Count { get; private set; }

    // Hash function: turns the id text into a bucket number
    int Hash(string key)
    {
        int h = 0;
        foreach (char ch in key) h = (h * 31 + ch) % buckets.Length;
        return h;
    }

    // Add or update. Average time O(1)
    public void Add(Product p)
    {
        int i = Hash(p.Id);
        for (var n = buckets[i]; n != null; n = n.Next)
            if (n.Key == p.Id) { n.Value = p; return; }   // same id: update
        var node = new Node(p.Id, p);
        node.Next = buckets[i];                            // put at front of the chain
        buckets[i] = node;
        Count++;
    }

    // Find by id. Average time O(1). Returns null if not found
    public Product? Get(string id)
    {
        for (var n = buckets[Hash(id)]; n != null; n = n.Next)
            if (n.Key == id) return n.Value;
        return null;
    }
}
