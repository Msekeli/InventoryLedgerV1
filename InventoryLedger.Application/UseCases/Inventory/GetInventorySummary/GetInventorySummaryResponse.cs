using InventoryLedger.Application.DTOs;

namespace InventoryLedger.Application.UseCases.Inventory.GetInventorySummary;

public class GetInventorySummaryResponse
{
    public IEnumerable<InventorySummaryDto> Items { get; set; }
        = new List<InventorySummaryDto>();
}

