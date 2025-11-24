using InventoryLedger.Application.DTOs;

namespace InventoryLedger.Application.UseCases.Items.GetItems;

public class GetItemsResponse
{
    public IEnumerable<ItemDto> Items { get; set; } = new List<ItemDto>();
}
