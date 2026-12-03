namespace StockComparison;

public sealed class CSharpStockCheck : IStockCheck
{
    private const string KnownSku = "MS-42";
    private const int Available = 5;

    public StockOutcome Check(string? sku, int quantity)
    {
        if (string.IsNullOrWhiteSpace(sku) || quantity <= 0)
            return StockOutcome.Invalid;

        if (!string.Equals(sku, KnownSku, StringComparison.Ordinal))
            return StockOutcome.NotFound;

        if (quantity > Available)
            return StockOutcome.Conflict;

        return StockOutcome.Success;
    }
}
