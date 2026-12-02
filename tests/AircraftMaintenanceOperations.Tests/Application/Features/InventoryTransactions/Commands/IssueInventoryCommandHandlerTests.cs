namespace AircraftMaintenanceOperations.Tests.Application.Features.InventoryTransactions.Commands;

[TestClass]
public class IssueInventoryCommandHandlerTests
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

    private static WorkOrder CreateWorkOrder() =>
        WorkOrder.Create(
            "WO-TEST-001",
            Guid.NewGuid(),
            Guid.NewGuid(),
            MaintenancePriority.Medium,
            DateTime.UtcNow.AddDays(7),
            "Test work order");

    private static WorkOrder CreateInProgressWorkOrder()
    {
        var workOrder = CreateWorkOrder();
        var technician = Technician.Create(
            "TECH-001",
            "John",
            "Smith",
            "john.smith@test.com",
            "403-555-0100",
            CertificationLevel.Intermediate,
            5);

        var assignment = workOrder.AssignTechnician(technician, "Technician assigned.", Guid.NewGuid());
        Assert.IsTrue(assignment.IsSuccess);

        var progress = workOrder.InProgress("Maintenance started.");
        Assert.IsTrue(progress.IsSuccess);

        return workOrder;
    }

    private static IssueInventoryCommandHandler CreateHandler(
        AircraftMaintenanceDbContext dbContext,
        Guid userId,
        params string[] roles) =>
        new(dbContext, new FakeCurrentUserService(userId, roles));

    [TestMethod]
    public async Task Handle_WithValidQuantity_ShouldDecreaseStockAndCreateIssueAndTransaction()
    {
        await using var dbContext = CreateDbContext();
        var userId = Guid.NewGuid();
        var part = CreatePart();
        var location = CreateLocation();
        var workOrder = CreateInProgressWorkOrder();
        var stock = InventoryStock.Create(part, 10, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        dbContext.WorkOrders.Add(workOrder);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, userId, "InventoryClerk");
        var command = new IssueInventoryCommand(
            part.Id,
            workOrder.Id,
            4,
            location.Id,
            InventoryCondition.Serviceable,
            "Issued for maintenance");

        var result = await handler.Handle(command, CancellationToken.None);

        var updatedStock = await dbContext.InventoryStocks.SingleAsync();
        var issue = await dbContext.InventoryIssues.SingleAsync();
        var transaction = await dbContext.InventoryTransactions.SingleAsync(t => t.Id == result.Id);

        Assert.AreEqual(6, updatedStock.Quantity);

        Assert.AreEqual(part.Id, issue.InventoryPartId);
        Assert.AreEqual(workOrder.Id, issue.WorkOrderId);
        Assert.AreEqual(location.Id, issue.InventoryLocationId);
        Assert.AreEqual(InventoryCondition.Serviceable, issue.Condition);
        Assert.AreEqual(4, issue.QuantityIssued);
        Assert.AreEqual(userId, issue.IssuedByUserId);
        Assert.AreEqual("Issued for maintenance", issue.Notes);

        Assert.AreEqual(part.Id, transaction.InventoryPartId);
        Assert.AreEqual(location.Id, transaction.InventoryLocationId);
        Assert.AreEqual(workOrder.Id, transaction.WorkOrderId);
        Assert.AreEqual(InventoryCondition.Serviceable, transaction.Condition);
        Assert.AreEqual(InventoryTransactionType.Issue, transaction.TransactionType);
        Assert.AreEqual(4, transaction.Quantity);
        Assert.AreEqual(10, transaction.QuantityBefore);
        Assert.AreEqual(6, transaction.QuantityAfter);
        Assert.AreEqual(userId, transaction.PerformedByUserId);
        Assert.AreEqual("Issued for maintenance", transaction.Reason);
    }

    [TestMethod]
    public async Task Handle_WhenQuantityExceedsStock_ShouldThrowAndNotCreateIssueOrTransaction()
    {
        await using var dbContext = CreateDbContext();
        var part = CreatePart();
        var location = CreateLocation();
        var workOrder = CreateInProgressWorkOrder();
        var stock = InventoryStock.Create(part, 5, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        dbContext.WorkOrders.Add(workOrder);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, Guid.NewGuid(), "InventoryClerk");
        var command = new IssueInventoryCommand(part.Id, workOrder.Id, 10, location.Id, InventoryCondition.Serviceable, "Too much stock");

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(5, (await dbContext.InventoryStocks.SingleAsync()).Quantity);
        Assert.AreEqual(0, await dbContext.InventoryIssues.CountAsync());
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithZeroQuantity_ShouldThrowAndNotCreateIssueOrTransaction()
    {
        await using var dbContext = CreateDbContext();
        var part = CreatePart();
        var location = CreateLocation();
        var workOrder = CreateInProgressWorkOrder();
        var stock = InventoryStock.Create(part, 10, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        dbContext.WorkOrders.Add(workOrder);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, Guid.NewGuid(), "InventoryClerk");
        var command = new IssueInventoryCommand(part.Id, workOrder.Id, 0, location.Id, InventoryCondition.Serviceable, "Zero issue");

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(10, (await dbContext.InventoryStocks.SingleAsync()).Quantity);
        Assert.AreEqual(0, await dbContext.InventoryIssues.CountAsync());
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithoutInventoryAuthorization_ShouldThrow()
    {
        await using var dbContext = CreateDbContext();
        var handler = CreateHandler(dbContext, Guid.NewGuid(), "Technician");
        var command = new IssueInventoryCommand(
            Guid.NewGuid(), Guid.NewGuid(), 1, Guid.NewGuid(), InventoryCondition.Serviceable, "Unauthorized");

        await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(0, await dbContext.InventoryIssues.CountAsync());
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WithMissingWorkOrder_ShouldThrowAndLeaveStockUnchanged()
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
        var command = new IssueInventoryCommand(part.Id, Guid.NewGuid(), 2, location.Id, InventoryCondition.Serviceable, "Missing work order");

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(10, (await dbContext.InventoryStocks.SingleAsync()).Quantity);
        Assert.AreEqual(0, await dbContext.InventoryIssues.CountAsync());
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    [TestMethod]
    public async Task Handle_WhenWorkOrderIsNotInProgress_ShouldThrowAndLeaveStockUnchanged()
    {
        await using var dbContext = CreateDbContext();
        var part = CreatePart();
        var location = CreateLocation();
        var workOrder = CreateWorkOrder();
        var stock = InventoryStock.Create(part, 10, location, InventoryCondition.Serviceable);

        dbContext.InventoryParts.Add(part);
        dbContext.InventoryLocations.Add(location);
        dbContext.InventoryStocks.Add(stock);
        dbContext.WorkOrders.Add(workOrder);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, Guid.NewGuid(), "InventoryClerk");
        var command = new IssueInventoryCommand(part.Id, workOrder.Id, 2, location.Id, InventoryCondition.Serviceable, "WO not active");

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));

        Assert.AreEqual(10, (await dbContext.InventoryStocks.SingleAsync()).Quantity);
        Assert.AreEqual(0, await dbContext.InventoryIssues.CountAsync());
        Assert.AreEqual(0, await dbContext.InventoryTransactions.CountAsync());
    }

    private sealed class FakeCurrentUserService(Guid userId, IEnumerable<string> roles) : ICurrentUserService
    {
        public Guid UserId => userId;
        public IReadOnlyCollection<string> Roles { get; } = roles.ToArray();

        public Task<Guid> GetDomainUserIdAsync(CancellationToken cancellationToken) => Task.FromResult(userId);
    }
}
