namespace InventoryLedger.Application.UseCases.Items.CreateItem;

public class CreateItemRequest
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int LowStockThreshold { get; set; }
}
