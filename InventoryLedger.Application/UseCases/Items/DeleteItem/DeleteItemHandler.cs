using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Items.DeleteItem;

public class DeleteItemHandler
{
    private readonly IItemRepository _itemRepository;

    public DeleteItemHandler(IItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<DeleteItemResponse> HandleAsync(DeleteItemRequest request)
    {
        return new DeleteItemResponse();
    }
}
