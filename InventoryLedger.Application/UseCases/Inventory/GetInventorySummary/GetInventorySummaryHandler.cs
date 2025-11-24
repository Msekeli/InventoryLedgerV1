using InventoryLedger.Application.DTOs;
using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Inventory.GetInventorySummary;

public class GetInventorySummaryHandler
{
    private readonly IItemRepository _itemRepository;
    private readonly IStockTransactionRepository _transactionRepository;

    public GetInventorySummaryHandler(
        IItemRepository itemRepository,
        IStockTransactionRepository transactionRepository)
    {
        _itemRepository = itemRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<GetInventorySummaryResponse> HandleAsync(GetInventorySummaryRequest request)
    {
        // Implementation later
        return new GetInventorySummaryResponse();
    }
}
