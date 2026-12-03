namespace StockComparison;

public interface IStockCheck
{
    StockOutcome Check(string? sku, int quantity);
}

public enum StockOutcome
{
    Success,
    Invalid,
    NotFound,
    Conflict
}
