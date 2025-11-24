using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Items.GetItems;

public class GetItemsHandler
{
    private readonly IItemRepository _itemRepository;

    public GetItemsHandler(IItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<GetItemsResponse> HandleAsync(GetItemsRequest request)
    {
        return new GetItemsResponse();
    }
}
