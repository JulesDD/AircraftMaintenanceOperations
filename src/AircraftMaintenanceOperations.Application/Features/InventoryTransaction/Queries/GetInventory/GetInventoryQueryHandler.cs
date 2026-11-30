namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Queries.GetInventory;

public record GetInventoryQueryHandler(IAircraftMaintenanceDbContext DbContext) : IQueryHandler<GetInventoryQuery, GetInventoryQueryResult>
{
    public async Task<GetInventoryQueryResult> Handle(GetInventoryQuery query, CancellationToken cancellationToken)
    {
        var inventoryItems = await DbContext.InventoryParts
            .AsNoTracking()
            .OrderBy(i => i.PartNumber)
            .Select(i => new InventoryDto(
                i.PartNumber,
                i.Description,
                i.Type,
                i.MinimumQuantity,
                DbContext.InventoryStocks
                    .Where(s => s.InventoryPartId == i.Id)
                    .Select(s => new InventoryStockDto(
                        s.InventoryLocationId,
                        s.Location.Name,
                        s.Condition,
                        s.Quantity
                    ))
                    .ToList()
            ))
            .ToListAsync(cancellationToken);

        return new GetInventoryQueryResult(inventoryItems);
    }
}
