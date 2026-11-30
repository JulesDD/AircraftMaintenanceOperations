namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Queries.GetInventoryById;

public class GetInventoryByIdQueryHandler(IAircraftMaintenanceDbContext DbContext) : IQueryHandler<GetInventoryByIdQuery, GetInventoryByIdQueryResult>
{
    public async Task<GetInventoryByIdQueryResult> Handle(GetInventoryByIdQuery request, CancellationToken cancellationToken)
    {
        var inventoryItem = await DbContext.InventoryParts
            .AsNoTracking()
            .Where(i => i.Id == request.InventoryId)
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
            .FirstOrDefaultAsync(cancellationToken);

        return new GetInventoryByIdQueryResult(inventoryItem);
    }
}
