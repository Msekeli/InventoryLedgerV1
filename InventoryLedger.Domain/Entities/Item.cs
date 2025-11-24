namespace InventoryLedger.Domain.Entities;

public class Item
{
    public int Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int LowStockThreshold { get; set; }

    // Optional helper method - great for reporting & summary
    public bool IsLowStock(int currentQuantity)
    {
        return currentQuantity < LowStockThreshold;
    }

    // Basic domain validation - optional but clean
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Sku))
            throw new ArgumentException("SKU cannot be empty.");

        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name cannot be empty.");

        if (UnitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        if (LowStockThreshold < 0)
            throw new ArgumentException("Low stock threshold cannot be negative.");
    }
}
