namespace InventoryLedger.Application.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

