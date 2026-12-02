// One product row from engine_products.csv
public class Product
{
    public string Id = "", Name = "", Category = "";
    public double Price, Rating, RatingCount;
    public double SupplierCost, ShippingCost, AdCost, ReturnRate;
    public double Score;   // placeholder score until the team fixes the final formula

    // Profit per sale = selling price minus all costs
    public double Profit => Price - SupplierCost - ShippingCost - AdCost;
}
