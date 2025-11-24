namespace InventoryLedger.Application.UseCases.Transactions.RecordTransaction;

public class RecordTransactionRequest
{
    public int ItemId { get; set; }
    public int QuantityChange { get; set; }
    public string Notes { get; set; } = string.Empty;
}
