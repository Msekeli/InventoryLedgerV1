namespace InventoryLedger.Domain.Entities;

public class StockTransaction
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    // Positive for stock-in, negative for stock-out
    public int QuantityChange { get; set; }

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public void Validate()
    {
        if (QuantityChange == 0)
            throw new ArgumentException("Quantity change cannot be zero.");
    }
}
