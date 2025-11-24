using InventoryLedger.Application.DTOs;

namespace InventoryLedger.Application.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<InventorySummaryDto>> GetInventorySummaryAsync();
}

