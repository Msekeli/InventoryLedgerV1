using InventoryLedger.Application.DTOs;

namespace InventoryLedger.Application.UseCases.Transactions.GetItemTransactions;

public class GetItemTransactionsResponse
{
    public IEnumerable<StockTransactionDto> Transactions { get; set; }
        = new List<StockTransactionDto>();
}

