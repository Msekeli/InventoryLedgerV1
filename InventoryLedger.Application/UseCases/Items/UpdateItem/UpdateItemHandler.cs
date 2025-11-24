using InventoryLedger.Domain.Interfaces;

namespace InventoryLedger.Application.UseCases.Items.UpdateItem;

public class UpdateItemHandler
{
    private readonly IItemRepository _itemRepository;

    public UpdateItemHandler(IItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<UpdateItemResponse> HandleAsync(UpdateItemRequest request)
    {
        return new UpdateItemResponse();
    }
}
