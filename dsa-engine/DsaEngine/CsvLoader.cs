using System.Globalization;

public static class CsvLoader
{
    // Reads engine_products.csv into a List of Product. Time: O(n)
    public static List<Product> Load(string path)
    {
        var list = new List<Product>();
        foreach (var line in File.ReadLines(path).Skip(1))      // skip header row
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var c = line.Split(',');
            if (c.Length < 11) continue;                          // skip broken rows
            list.Add(new Product
            {
                Id = c[0], Name = c[1], Category = c[2],
                Price = D(c[3]), Rating = D(c[4]), RatingCount = D(c[5]),
                SupplierCost = D(c[6]), ShippingCost = D(c[7]),
                AdCost = D(c[8]), ReturnRate = D(c[9]), Score = D(c[10])
            });
        }
        return list;
    }

    static double D(string s) => double.Parse(s, CultureInfo.InvariantCulture);
}
