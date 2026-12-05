// AVL tree = Binary Search Tree (BST) that keeps itself balanced.
// BST rule: smaller prices go LEFT, bigger prices go RIGHT.
// AVL rule: the heights of the left and right side of every node differ by at most 1.
// If the rule breaks, we fix it with a rotation. So search stays fast: O(log n).
public class MyAvlTree
{
    class Node
    {
        public double Price;
        public List<Product> Items = new List<Product>();   // products with exactly this price
        public Node? Left, Right;
        public int Height = 1;
    }

    Node? root;
    public int Count { get; private set; }        // number of products stored
    public int Height => H(root);                 // height of the whole tree

    int H(Node? n) => n == null ? 0 : n.Height;
    void UpdateHeight(Node n) => n.Height = 1 + Math.Max(H(n.Left), H(n.Right));
    int Balance(Node n) => H(n.Left) - H(n.Right);   // > 1 means too heavy on the left

    // Rotation 1: the LEFT side is too heavy
    Node RotateRight(Node y)
    {
        var x = y.Left!;
        y.Left = x.Right;
        x.Right = y;
        UpdateHeight(y); UpdateHeight(x);
        return x;                                  // x is the new top
    }

    // Rotation 2: the RIGHT side is too heavy
    Node RotateLeft(Node x)
    {
        var y = x.Right!;
        x.Right = y.Left;
        y.Left = x;
        UpdateHeight(x); UpdateHeight(y);
        return y;                                  // y is the new top
    }

    // Insert a product. Time O(log n)
    public void Insert(Product p) { root = Insert(root, p); Count++; }

    Node Insert(Node? n, Product p)
    {
        if (n == null) { var fresh = new Node { Price = p.Price }; fresh.Items.Add(p); return fresh; }

        if (p.Price < n.Price) n.Left = Insert(n.Left, p);
        else if (p.Price > n.Price) n.Right = Insert(n.Right, p);
        else { n.Items.Add(p); return n; }          // same price: keep in the same node

        UpdateHeight(n);
        int b = Balance(n);
        if (b > 1 && p.Price < n.Left!.Price) return RotateRight(n);                                  // Left-Left
        if (b < -1 && p.Price > n.Right!.Price) return RotateLeft(n);                                 // Right-Right
        if (b > 1 && p.Price > n.Left!.Price) { n.Left = RotateLeft(n.Left); return RotateRight(n); } // Left-Right
        if (b < -1 && p.Price < n.Right!.Price) { n.Right = RotateRight(n.Right!); return RotateLeft(n); } // Right-Left
        return n;
    }

    // Find all products with min <= price <= max. Result is in increasing price order.
    // Time O(log n + k) where k = number of products found
    public List<Product> RangeSearch(double min, double max)
    {
        var result = new List<Product>();
        Range(root, min, max, result);
        return result;
    }

    void Range(Node? n, double min, double max, List<Product> result)
    {
        if (n == null) return;
        if (min < n.Price) Range(n.Left, min, max, result);      // left side may hold answers
        if (n.Price >= min && n.Price <= max) result.AddRange(n.Items);
        if (max > n.Price) Range(n.Right, min, max, result);     // right side may hold answers
    }
}
