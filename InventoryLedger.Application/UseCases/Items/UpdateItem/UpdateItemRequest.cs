namespace InventoryLedger.Application.UseCases.Items.UpdateItem;

public class UpdateItemRequest
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int LowStockThreshold { get; set; }
}
