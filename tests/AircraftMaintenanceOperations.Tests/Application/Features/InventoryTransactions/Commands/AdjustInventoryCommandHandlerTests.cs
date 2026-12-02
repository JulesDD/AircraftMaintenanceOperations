namespace AircraftMaintenanceOperations.Tests.Application.Features.InventoryTransactions.Commands;

[TestClass]
public class AdjustInventoryCommandHandlerTests
{
    private static AircraftMaintenanceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AircraftMaintenanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AircraftMaintenanceDbContext(options);
    }

    private static InventoryPart CreatePart() =>
        InventoryPart.Create("BRK-001", "Brake Assembly", InventoryPartType.Rotable, InventoryTrackingMode.SerialTracked, 5);

    private static InventoryLocation CreateLocation() =>
        InventoryLocation.Create("A-01", "Calgary Hangar");

    private static AdjustInventoryCommandHandler CreateHandler(
        AircraftMaintenanceDbContext dbContext,
        Guid userId,
        params string[] roles) =>
        new(dbContext, new FakeCurrentUserService(userId, roles));

    [TestMethod]
    public async Task Handle_WithPositiveAdjustment_ShouldIncreaseStockAndCreateTransaction()
    {
        await using var dbContext = CreateDbContext();
        var userId = Guid.NewGuid();
        var part = CreatePart();
        var location = CreateLocation();
        var stock = InventoryStock.Create(part, 10, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, userId, "InventoryClerk");
        var command = new AdjustInventoryCommand(
            part.Id, 5, location.Id, InventoryCondition.Serviceable, "Physical count correction");

        var result = await handler.Handle(command, CancellationToken.None);

        var updatedStock = await dbContext.InventoryStocks.SingleAsync();
        var transaction = await dbContext.InventoryTransactions.SingleAsync(t => t.Id == result.Id);

        Assert.AreEqual(15, updatedStock.Quantity);
        Assert.AreEqual(part.Id, transaction.InventoryPartId);
        Assert.AreEqual(location.Id, transaction.InventoryLocationId);
        Assert.AreEqual(InventoryCondition.Serviceable, transaction.Condition);
        Assert.AreEqual(InventoryTransactionType.Adjustment, transaction.TransactionType);
        Assert.AreEqual(5, transaction.Quantity);
        Assert.AreEqual(10, transaction.QuantityBefore);
        Assert.AreEqual(15, transaction.QuantityAfter);
        Assert.AreEqual(userId, transaction.PerformedByUserId);
        Assert.IsNull(transaction.WorkOrderId);
        Assert.AreEqual("Physical count correction", transaction.Reason);
    }

    [TestMethod]
    public async Task Handle_WithNegativeAdjustment_ShouldDecreaseStockAndCreateTransaction()
    {
        await using var dbContext = CreateDbContext();
        var userId = Guid.NewGuid();
        var part = CreatePart();
        var location = CreateLocation();
        var stock = InventoryStock.Create(part, 10, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, userId, "InventoryClerk");
        var command = new AdjustInventoryCommand(
            part.Id, -4, location.Id, InventoryCondition.Serviceable, "Damaged stock correction");

        var result = await handler.Handle(command, CancellationToken.None);

        var updatedStock = await dbContext.InventoryStocks.SingleAsync();
        var transaction = await dbContext.InventoryTransactions.SingleAsync(t => t.Id == result.Id);

        Assert.AreEqual(6, updatedStock.Quantity);
        Assert.AreEqual(InventoryTransactionType.Adjustment, transaction.TransactionType);
        Assert.AreEqual(4, transaction.Quantity);
        Assert.AreEqual(10, transaction.QuantityBefore);
        Assert.AreEqual(6, transaction.QuantityAfter);
        Assert.AreEqual(userId, transaction.PerformedByUserId);
        Assert.AreEqual("Damaged stock correction", transaction.Reason);
    }

    [TestMethod]
    public async Task Handle_WithZeroAdjustment_ShouldThrowAndLeaveStockUnchanged()
    {
        await using var dbContext = CreateDbContext();
        var part = CreatePart();
        var location = CreateLocation();
        var stock = InventoryStock.Create(part, 10, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, Guid.NewGuid(), "InventoryClerk");
        var command = new AdjustInventoryCommand(
            part.Id, 0, location.Id, InventoryCondition.Serviceable, "Zero adjustment");

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(10, (await dbContext.InventoryStocks.SingleAsync()).Quantity);
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WhenAdjustmentWouldMakeStockNegative_ShouldThrowAndLeaveStockUnchanged()
    {
        await using var dbContext = CreateDbContext();
        var part = CreatePart();
        var location = CreateLocation();
        var stock = InventoryStock.Create(part, 5, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, Guid.NewGuid(), "InventoryClerk");
        var command = new AdjustInventoryCommand(
            part.Id, -10, location.Id, InventoryCondition.Serviceable, "Invalid reduction");

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(5, (await dbContext.InventoryStocks.SingleAsync()).Quantity);
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithoutInventoryAuthorization_ShouldThrow()
    {
        await using var dbContext = CreateDbContext();
        var handler = CreateHandler(dbContext, Guid.NewGuid(), "Technician");
        var command = new AdjustInventoryCommand(
            Guid.NewGuid(), 5, Guid.NewGuid(), InventoryCondition.Serviceable, "Unauthorized");

        await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithMissingStockBalance_ShouldThrowAndNotCreateTransaction()
    {
        await using var dbContext = CreateDbContext();
        var part = CreatePart();
        var location = CreateLocation();

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, Guid.NewGuid(), "InventoryClerk");
        var command = new AdjustInventoryCommand(
            part.Id, 5, location.Id, InventoryCondition.Serviceable, "Missing balance");

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    private sealed class FakeCurrentUserService(Guid userId, IEnumerable<string> roles) : ICurrentUserService
    {
        public Guid UserId => userId;
        public IReadOnlyCollection<string> Roles { get; } = roles.ToArray();

        public Task<Guid> GetDomainUserIdAsync(CancellationToken cancellationToken) => Task.FromResult(userId);
    }
}
