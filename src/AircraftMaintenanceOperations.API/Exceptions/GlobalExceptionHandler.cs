using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AircraftMaintenanceOperations.API.Exceptions;

public sealed class GlobalExceptionHandler( ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string InventoryStockIndex = "IX_InventoryStocks_InventoryPartId_InventoryLocationId_Condition";

    private const string InventoryLotStockIndex = "IX_InventoryLotStock_InventoryLotId_InventoryLocationId_Condition";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var isInventoryStockDuplicate = exception is DbUpdateException dbUpdateException && IsInventoryStockDuplicate(dbUpdateException);

        var statusCode = exception switch
        {
            ValidationException => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            ForbiddenException => StatusCodes.Status403Forbidden,

            DbUpdateConcurrencyException => StatusCodes.Status409Conflict,

            _ when isInventoryStockDuplicate => StatusCodes.Status409Conflict,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            DomainException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        // Log the exception only once.
        if (exception is DbUpdateConcurrencyException)
        {
            logger.LogWarning(exception, "A database concurrency conflict occurred.");
        }
        else if (isInventoryStockDuplicate)
        {
            logger.LogWarning(exception, "A duplicate inventory stock balance was detected.");
        }
        else if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "An unhandled exception occurred.");
        }
        else
        {
            logger.LogWarning("Request failed with status code {StatusCode}.", statusCode);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Type = $"https://httpstatuses.com/{statusCode}",

            Title = statusCode switch
            {
                StatusCodes.Status400BadRequest => "Bad Request",
                StatusCodes.Status401Unauthorized => "Unauthorized",
                StatusCodes.Status403Forbidden => "Forbidden",
                StatusCodes.Status409Conflict => "Conflict",
                _ => "Internal Server Error"
            },

            Detail = exception switch
            {
                DbUpdateConcurrencyException =>
                    "This record was modified by another request. " +
                    "Reload the latest data and try again.",

                _ when isInventoryStockDuplicate =>
                    "An inventory balance for this part, location, " +
                    "and condition was created by another request. " +
                    "Reload the latest inventory data and try again.",

                _ when statusCode == StatusCodes.Status500InternalServerError =>
                    "An unexpected error occurred.",

                _ => exception.Message
            }
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static bool IsInventoryStockDuplicate(DbUpdateException exception)
    {
        var sqlException = FindSqlException(exception);

        if (sqlException is null)
            return false;

        foreach (SqlError error in sqlException.Errors)
        {
            // SQL Server:
            // 2601 = Duplicate key in unique index
            // 2627 = Unique constraint violation
            if (error.Number is not (2601 or 2627))
                continue;

            if (error.Message.Contains(InventoryStockIndex, StringComparison.OrdinalIgnoreCase) ||
                error.Message.Contains(InventoryLotStockIndex, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static SqlException? FindSqlException(
        Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException!)
        {
            if (current is SqlException sqlException)
                return sqlException;
        }

        return null;
    }
}
