using MonadicSharp;

namespace StockComparison;

public sealed class MonadicStockCheck : IStockCheck
{
    private const string KnownSku = "MS-42";
    private const int Available = 5;

    public StockOutcome Check(string? sku, int quantity) =>
        Validate(sku, quantity)
            .Bind(FindStock)
            .Bind(CheckQuantity)
            .Match(
                _ => StockOutcome.Success,
                error => error.Type switch
                {
                    ErrorType.Validation => StockOutcome.Invalid,
                    ErrorType.NotFound => StockOutcome.NotFound,
                    ErrorType.Conflict => StockOutcome.Conflict,
                    _ => throw new InvalidOperationException($"Unexpected stock error type: {error.Type}")
                });

    private static Result<StockRequest> Validate(string? sku, int quantity) =>
        string.IsNullOrWhiteSpace(sku) || quantity <= 0
            ? Result.Failure<StockRequest>(Error.Validation("A nonblank SKU and positive quantity are required."))
            : Result.Success(new StockRequest(sku, quantity));

    private static Result<Stock> FindStock(StockRequest request) =>
        string.Equals(request.Sku, KnownSku, StringComparison.Ordinal)
            ? Result.Success(new Stock(request.Quantity, Available))
            : Result.Failure<Stock>(Error.NotFound("Product", request.Sku));

    private static Result<Stock> CheckQuantity(Stock stock) =>
        stock.Quantity <= stock.Available
            ? Result.Success(stock)
            : Result.Failure<Stock>(Error.Conflict("Requested quantity exceeds available stock."));

    private sealed record StockRequest(string Sku, int Quantity);
    private sealed record Stock(int Quantity, int Available);
}
