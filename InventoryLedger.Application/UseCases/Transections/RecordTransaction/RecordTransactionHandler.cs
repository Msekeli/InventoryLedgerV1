using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Transactions.RecordTransaction;

public class RecordTransactionHandler
{
    private readonly IStockTransactionRepository _transactionRepository;

    public RecordTransactionHandler(IStockTransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<RecordTransactionResponse> HandleAsync(RecordTransactionRequest request)
    {
        // Implementation later
        return new RecordTransactionResponse();
    }
}
