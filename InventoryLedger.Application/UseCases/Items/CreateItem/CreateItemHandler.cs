using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Items.CreateItem;

public class CreateItemHandler
{
    // dependency will be injected
    private readonly IItemRepository _itemRepository;

    public CreateItemHandler(IItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<CreateItemResponse> HandleAsync(CreateItemRequest request)
    {
        // logic will be added later
        return new CreateItemResponse();
    }
}
