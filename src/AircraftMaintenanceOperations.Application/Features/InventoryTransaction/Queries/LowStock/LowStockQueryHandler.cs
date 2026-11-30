
namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Queries.LowStock;

public record LowStockQueryHandler(IAircraftMaintenanceDbContext DbContext)
    : IQueryHandler<LowStockQuery, LowStockQueryResult>
{
    public async Task<LowStockQueryResult> Handle(
        LowStockQuery request,
        CancellationToken cancellationToken)
    {
        var lowStockItems = await DbContext.InventoryParts
            .AsNoTracking()
            .Where(part =>
                (DbContext.InventoryStocks
                    .Where(stock =>
                        stock.InventoryPartId == part.Id &&
                        stock.Condition == InventoryCondition.Serviceable)
                    .Sum(stock => (int?)stock.Quantity) ?? 0)
                <= part.MinimumQuantity)
            .OrderBy(part => part.PartNumber)
            .Select(part => new InventoryDto(
                part.PartNumber,
                part.Description,
                part.Type,
                part.MinimumQuantity,
                DbContext.InventoryStocks
                    .Where(stock => stock.InventoryPartId == part.Id)
                    .Select(stock => new InventoryStockDto(
                        stock.InventoryLocationId,
                        stock.Location.Name,
                        stock.Condition,
                        stock.Quantity
                    ))
                    .ToList()
            ))
            .ToListAsync(cancellationToken);

        return new LowStockQueryResult(lowStockItems);
    }
}
