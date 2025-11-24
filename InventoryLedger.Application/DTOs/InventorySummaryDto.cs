namespace InventoryLedger.Application.DTOs;

public class InventorySummaryDto
{
    public int ItemId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CurrentQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalValue => CurrentQuantity * UnitPrice;
    public bool IsLowStock { get; set; }
}
