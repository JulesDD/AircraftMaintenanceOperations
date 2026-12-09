namespace AircraftMaintenanceOperations.Tests.Integration.Inventory;

[TestClass]
public class ReceiveInventoryConcurrencyTests
{
    private const string InventoryStockIndex = "IX_InventoryStocks_InventoryPartId_InventoryLocationId_Condition";

    private string? _connectionString;

    [TestMethod]
    public async Task Handle_WhenTwoReceiptsCreateSameStockRecord_OnlyOneShouldSucceed()
    {
        // Arrange: create an isolated database for this test.
        var databaseName = $"AircraftMaintenanceConcurrencyTests_{Guid.NewGuid():N}";

        _connectionString =
            $"Server=(localdb)\\MSSQLLocalDB;" +
            $"Database={databaseName};" +
            "Trusted_Connection=True;" +
            "MultipleActiveResultSets=True;" +
            "Encrypt=False;";

        var part = InventoryPart.Create(
            "CONC-001",
            "Concurrency Test Part",
            InventoryPartType.Rotable,
            InventoryTrackingMode.Untracked,
            minimumQuantity: 0);

        var location = InventoryLocation.Create(
            "CONC-LOC",
            "Concurrency Test Location");

        // Apply the real SQL Server migrations and seed the required records.
        await using (var setupContext = CreateDbContext(_connectionString))
        {
            await setupContext.Database.MigrateAsync();

            setupContext.InventoryParts.Add(part);
            setupContext.InventoryLocations.Add(location);

            await setupContext.SaveChangesAsync();
        }

        // Both handlers must reach SaveChangesAsync before either can continue.
        var barrier = new SaveChangesBarrierInterceptor(expectedParticipants: 2);

        await using var contextOne = CreateDbContext(_connectionString, barrier);
        await using var contextTwo = CreateDbContext(_connectionString, barrier);

        var userId = Guid.NewGuid();
        var handlerOne = CreateHandler(contextOne, userId);
        var handlerTwo = CreateHandler(contextTwo, userId);

        var command = new ReceiveInventoryCommand(
            part.Id,
            location.Id,
            5,
            "Concurrent receipt test");

        // Act: execute both receipts concurrently.
        var attempts = await Task.WhenAll(
            CaptureReceiptAsync(handlerOne, command),
            CaptureReceiptAsync(handlerTwo, command));

        // Assert: exactly one succeeds.
        Assert.AreEqual(1, attempts.Count(attempt => attempt.Succeeded), "Exactly one concurrent receipt should succeed.");

        var failedAttempt = attempts.Single(attempt => !attempt.Succeeded);

        Assert.IsTrue(failedAttempt.Exception is DbUpdateException, $"Expected DbUpdateException but received: {failedAttempt.Exception}");

        var updateException = (DbUpdateException)failedAttempt.Exception!;

        var sqlException = FindSqlException(updateException);

        Assert.IsNotNull(sqlException, "The duplicate-key exception should contain a SQL Server exception.");

        var duplicateIndexViolation = false;

        foreach (SqlError error in sqlException!.Errors)
        {
            if ((error.Number == 2601 || error.Number == 2627) &&
                error.Message.Contains(InventoryStockIndex, StringComparison.OrdinalIgnoreCase))
            {
                duplicateIndexViolation = true;
                break;
            }
        }

        Assert.IsTrue(duplicateIndexViolation, $"Expected a duplicate-key violation on {InventoryStockIndex}. " +
            $"Actual exception: {updateException}");

        // Verify the persisted database state using a fresh context.
        await using var verificationContext =
            CreateDbContext(_connectionString);

        var stock = await verificationContext.InventoryStocks.SingleAsync(
            item =>
                item.InventoryPartId == part.Id &&
                item.InventoryLocationId == location.Id &&
                item.Condition == InventoryCondition.Serviceable);

        var transactions = await verificationContext.InventoryTransactions
            .Where(transaction =>
                transaction.InventoryPartId == part.Id &&
                transaction.InventoryLocationId == location.Id)
            .ToListAsync();

        Assert.AreEqual(5, stock.Quantity);

        Assert.AreEqual(1, transactions.Count);

        var transaction = transactions.Single();

        Assert.AreEqual(InventoryTransactionType.Receipt, transaction.TransactionType);
        Assert.AreEqual(5, transaction.Quantity);
        Assert.AreEqual(0, transaction.QuantityBefore);
        Assert.AreEqual(5, transaction.QuantityAfter);
    }

    [TestCleanup]
    public async Task CleanupDatabaseAsync()
    {
        if (string.IsNullOrWhiteSpace(_connectionString)) return;
        await using var context = CreateDbContext(_connectionString);

        await context.Database.EnsureDeletedAsync();
    }

    private static AircraftMaintenanceDbContext CreateDbContext(string connectionString, IInterceptor? interceptor = null)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AircraftMaintenanceDbContext>().UseSqlServer(connectionString);
        if (interceptor is not null) optionsBuilder.AddInterceptors(interceptor);

        return new AircraftMaintenanceDbContext(optionsBuilder.Options);
    }

    private static ReceiveInventoryCommandHandler CreateHandler(AircraftMaintenanceDbContext context, Guid userId)
    {
        var currentUser = new FakeCurrentUserService(userId, new[] { "InventoryClerk" });
        return new ReceiveInventoryCommandHandler(context, currentUser);
    }

    private static async Task<ReceiptAttempt> CaptureReceiptAsync(ReceiveInventoryCommandHandler handler, ReceiveInventoryCommand command)
    {
        try
        {
            var result = await handler.Handle(command, CancellationToken.None);
            return new ReceiptAttempt(result, null);
        }
        catch (Exception exception)
        {
            return new ReceiptAttempt(null, exception);
        }
    }

    private static SqlException? FindSqlException(Exception exception)
    {
        for (var current = exception;
             current is not null;
             current = current.InnerException!)
        {
            if (current is SqlException sqlException) return sqlException;
        }

        return null;
    }

    private sealed record ReceiptAttempt(ReceiveInventoryCommandResult? Result, Exception? Exception)
    {
        public bool Succeeded => Result is not null;
    }

    private sealed class FakeCurrentUserService(Guid userId, IEnumerable<string> roles) : ICurrentUserService
    {
        public Guid UserId => userId;

        public IReadOnlyCollection<string> Roles { get; } = roles.ToArray();

        public Task<Guid> GetDomainUserIdAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(userId);
        }
    }

    private sealed class SaveChangesBarrierInterceptor(int expectedParticipants) : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource<bool> _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private int _arrivals;

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var arrivals = Interlocked.Increment(ref _arrivals);
            if (arrivals == expectedParticipants) _release.TrySetResult(true);

            await _release.Task.WaitAsync(TimeSpan.FromSeconds(20), cancellationToken);

            return result;
        }
    }
}
