using InventoryLedger.Application.UseCases.Inventory.GetInventorySummary;
using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Transactions.GetItemTransactions;

public class GetItemTransactionsHandler
{
    private readonly IStockTransactionRepository _transactionRepository;

    public GetItemTransactionsHandler(IStockTransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<GetInventorySummaryResponse> HandleAsync(GetItemTransactionsRequest request)
    {
        // Implementation later GetInventorySummaryResponse
        return new GetInventorySummaryResponse();
    }
}
