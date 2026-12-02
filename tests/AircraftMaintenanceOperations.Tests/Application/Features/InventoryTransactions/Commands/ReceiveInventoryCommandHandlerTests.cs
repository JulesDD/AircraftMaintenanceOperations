
namespace AircraftMaintenanceOperations.Tests.Application.Features.InventoryTransactions.Commands;

[TestClass]
public class ReceiveInventoryCommandHandlerTests
{
    private static AircraftMaintenanceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AircraftMaintenanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AircraftMaintenanceDbContext(options);
    }

    private static InventoryPart CreatePart()
    {
        return InventoryPart.Create(
            "BRK-001",
            "Brake Assembly",
            InventoryPartType.Rotable,
            InventoryTrackingMode.SerialTracked,
            5);
    }

    private static InventoryLocation CreateLocation()
    {
        return InventoryLocation.Create(
            "A-01",
            "Calgary Hangar");
    }

    private static ReceiveInventoryCommandHandler CreateHandler(AircraftMaintenanceDbContext dbContext, Guid userId, params string[] roles)
    {
        var currentUser = new FakeCurrentUserService(userId, roles);
        return new ReceiveInventoryCommandHandler(dbContext, currentUser);
    }

    [TestMethod]
    public async Task Handle_WithValidQuantityAndNoExistingStock_ShouldCreateStockAndTransaction()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var part = CreatePart();
        var location = CreateLocation();
        var userId = Guid.NewGuid();

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);

        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(
            dbContext,
            userId,
            "InventoryClerk");

        var command = new ReceiveInventoryCommand(
            part.Id,
            location.Id,
            5,
            "Received shipment");

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        var stock = await dbContext.InventoryStocks
            .SingleAsync(s =>
                s.InventoryPartId == part.Id &&
                s.InventoryLocationId == location.Id &&
                s.Condition == InventoryCondition.Serviceable);

        var transaction = await dbContext.InventoryTransactions
            .SingleAsync(t => t.Id == result.Id);

        Assert.AreEqual(5, stock.Quantity);

        Assert.AreEqual(InventoryTransactionType.Receipt, transaction.TransactionType);
        Assert.AreEqual(5, transaction.Quantity);
        Assert.AreEqual(0, transaction.QuantityBefore);
        Assert.AreEqual(5, transaction.QuantityAfter);

        Assert.AreEqual(part.Id, transaction.InventoryPartId);
        Assert.AreEqual(location.Id, transaction.InventoryLocationId);
        Assert.AreEqual(userId, transaction.PerformedByUserId);
        Assert.AreEqual("Received shipment", transaction.Reason);
        Assert.IsNull(transaction.WorkOrderId);
    }

    [TestMethod]
    public async Task Handle_WithExistingStock_ShouldIncreaseStockAndCreateTransaction()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var part = CreatePart();
        var location = CreateLocation();
        var userId = Guid.NewGuid();

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);

        var existingStock = InventoryStock.Create(
            part,
            10,
            location,
            InventoryCondition.Serviceable);

        dbContext.InventoryStocks.Add(existingStock);

        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(
            dbContext,
            userId,
            "InventoryClerk");

        var command = new ReceiveInventoryCommand(
            part.Id,
            location.Id,
            5,
            "Additional shipment");

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        var updatedStock = await dbContext.InventoryStocks
            .SingleAsync(s =>
                s.InventoryPartId == part.Id &&
                s.InventoryLocationId == location.Id &&
                s.Condition == InventoryCondition.Serviceable);

        var transaction = await dbContext.InventoryTransactions
            .SingleAsync(t => t.Id == result.Id);

        Assert.AreEqual(15, updatedStock.Quantity);

        Assert.AreEqual(5, transaction.Quantity);
        Assert.AreEqual(10, transaction.QuantityBefore);
        Assert.AreEqual(15, transaction.QuantityAfter);
        Assert.AreEqual("Additional shipment", transaction.Reason);
    }

    [TestMethod]
    public async Task Handle_WithoutAuthorization_ShouldThrowAndNotCreateTransaction()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var userId = Guid.NewGuid();

        var handler = CreateHandler(
            dbContext,
            userId,
            "Technician");

        var command = new ReceiveInventoryCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            5,
            "Unauthorized receipt");

        // Act & Assert
        await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(
            0,
            await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithMissingInventoryPart_ShouldThrowAndNotCreateTransaction()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var location = CreateLocation();

        dbContext.InventoryLocations.Add(location);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(
            dbContext,
            Guid.NewGuid(),
            "InventoryClerk");

        var command = new ReceiveInventoryCommand(
            Guid.NewGuid(),
            location.Id,
            5,
            "Missing part");

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(
            0,
            await dbContext.InventoryTransactions.CountAsync());

        Assert.AreEqual(
            0,
            await dbContext.InventoryStocks.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithMissingInventoryLocation_ShouldThrowAndNotCreateTransaction()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var part = CreatePart();

        dbContext.InventoryParts.Add(part);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(
            dbContext,
            Guid.NewGuid(),
            "InventoryClerk");

        var command = new ReceiveInventoryCommand(
            part.Id,
            Guid.NewGuid(),
            5,
            "Missing location");

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(
            0,
            await dbContext.InventoryTransactions.CountAsync());

        Assert.AreEqual(
            0,
            await dbContext.InventoryStocks.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithInactiveLocation_ShouldThrowAndNotCreateTransaction()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var part = CreatePart();
        var location = CreateLocation();

        location.Deactivate();

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);

        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(
            dbContext,
            Guid.NewGuid(),
            "InventoryClerk");

        var command = new ReceiveInventoryCommand(
            part.Id,
            location.Id,
            5,
            "Inactive location receipt");

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(
            0,
            await dbContext.InventoryTransactions.CountAsync());

        Assert.AreEqual(
            0,
            await dbContext.InventoryStocks.CountAsync());
    }

    private sealed class FakeCurrentUserService : ICurrentUserService
    {
        private readonly Guid _userId;

        public FakeCurrentUserService(Guid userId, IEnumerable<string> roles)
        {
            _userId = userId;
            Roles = roles.ToArray();
        }

        public Guid UserId => _userId;

        public IReadOnlyCollection<string> Roles { get; }

        public Task<Guid> GetDomainUserIdAsync(
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_userId);
        }
    }
}
