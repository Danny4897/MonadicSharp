using System.Text.Json.Serialization;

namespace StockComparison;

public sealed record StockRequest(string? Sku, [property: JsonRequired] int Quantity);

public static class StockHttp
{
    public static IResult ToResponse(StockOutcome outcome) => outcome switch
    {
        StockOutcome.Success => Results.Ok(new StockResponse("success")),
        StockOutcome.Invalid => Results.BadRequest(new StockResponse("invalid")),
        StockOutcome.NotFound => Results.NotFound(new StockResponse("not_found")),
        StockOutcome.Conflict => Results.Conflict(new StockResponse("conflict")),
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown stock outcome.")
    };

    private sealed record StockResponse(string Outcome);
}
