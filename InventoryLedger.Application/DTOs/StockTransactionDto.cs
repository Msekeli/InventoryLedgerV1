namespace InventoryLedger.Application.DTOs;

public class StockTransactionDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int QuantityChange { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
