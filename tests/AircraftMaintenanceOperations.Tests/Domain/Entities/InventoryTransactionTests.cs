namespace AircraftMaintenanceOperations.Tests.Domain.Entities;

[TestClass]
public class InventoryTransactionTests
{
    [TestMethod]
    public void Create_ShouldCreateValidReceiptTransaction()
    {
        var partId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var transactionDate = DateTime.UtcNow;

        var transaction = InventoryTransaction.Create(
            partId,
            InventoryTransactionType.Receipt,
            InventoryCondition.Serviceable,
            5,
            0,
            5,
            locationId,
            workOrderId: null,
            performedByUserId: userId,
            transactionDate: transactionDate,
            reason: "Received new stock");

        Assert.IsNotNull(transaction);
        Assert.AreEqual(partId, transaction.InventoryPartId);
        Assert.AreEqual(locationId, transaction.InventoryLocationId);
        Assert.AreEqual(userId, transaction.PerformedByUserId);
        Assert.AreEqual(InventoryTransactionType.Receipt, transaction.TransactionType);
        Assert.AreEqual(InventoryCondition.Serviceable, transaction.Condition);
        Assert.AreEqual(5, transaction.Quantity);
        Assert.AreEqual(0, transaction.QuantityBefore);
        Assert.AreEqual(5, transaction.QuantityAfter);
        Assert.IsNull(transaction.WorkOrderId);
        Assert.AreEqual(transactionDate, transaction.TransactionDate);
        Assert.AreEqual("Received new stock", transaction.Reason);
    }

    [TestMethod]
    public void Create_WhenQuantityIsZero_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryTransaction.Create(
                Guid.NewGuid(),
                InventoryTransactionType.Receipt,
                InventoryCondition.Serviceable,
                0,
                0,
                0,
                Guid.NewGuid(),
                null,
                Guid.NewGuid(),
                DateTime.UtcNow,
                "Invalid transaction"));
    }

    [TestMethod]
    public void Create_WhenQuantityIsNegative_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryTransaction.Create(
                Guid.NewGuid(),
                InventoryTransactionType.Receipt,
                InventoryCondition.Serviceable,
                -5,
                10,
                5,
                Guid.NewGuid(),
                null,
                Guid.NewGuid(),
                DateTime.UtcNow,
                "Invalid transaction"));
    }

    [TestMethod]
    public void Create_ShouldPreserveDecreaseForIssueTransaction()
    {
        var userId = Guid.NewGuid();
        var workOrderId = Guid.NewGuid();

        var transaction = InventoryTransaction.Create(
            Guid.NewGuid(),
            InventoryTransactionType.Issue,
            InventoryCondition.Serviceable,
            4,
            10,
            6,
            Guid.NewGuid(),
            workOrderId,
            userId,
            DateTime.UtcNow,
            "Issued for work order");

        Assert.AreEqual(InventoryTransactionType.Issue, transaction.TransactionType);
        Assert.AreEqual(10, transaction.QuantityBefore);
        Assert.AreEqual(6, transaction.QuantityAfter);
        Assert.AreEqual(workOrderId, transaction.WorkOrderId);
        Assert.AreEqual(userId, transaction.PerformedByUserId);
    }

    [TestMethod]
    public void Create_ShouldPreserveConditionLocationAndReason()
    {
        var locationId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var transaction = InventoryTransaction.Create(
            Guid.NewGuid(),
            InventoryTransactionType.Adjustment,
            InventoryCondition.Quarantine,
            3,
            10,
            13,
            locationId,
            null,
            userId,
            DateTime.UtcNow,
            "Quarantine adjustment");

        Assert.AreEqual(locationId, transaction.InventoryLocationId);
        Assert.AreEqual(InventoryCondition.Quarantine, transaction.Condition);
        Assert.AreEqual("Quarantine adjustment", transaction.Reason);
    }

    [TestMethod]
    public void Create_WhenQuantityBeforeIsZero_ShouldAllowFirstReceipt()
    {
        var transaction = InventoryTransaction.Create(
            Guid.NewGuid(),
            InventoryTransactionType.Receipt,
            InventoryCondition.Serviceable,
            2,
            0,
            2,
            Guid.NewGuid(),
            null,
            Guid.NewGuid(),
            DateTime.UtcNow,
            "Initial receipt");

        Assert.AreEqual(0, transaction.QuantityBefore);
        Assert.AreEqual(2, transaction.QuantityAfter);
    }

    [TestMethod]
    public void Create_WhenQuantityAfterIsZero_ShouldAllowFullIssue()
    {
        var transaction = InventoryTransaction.Create(
            Guid.NewGuid(),
            InventoryTransactionType.Issue,
            InventoryCondition.Serviceable,
            2,
            2,
            0,
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow,
            "Issued remaining stock");

        Assert.AreEqual(2, transaction.QuantityBefore);
        Assert.AreEqual(0, transaction.QuantityAfter);
    }
}
