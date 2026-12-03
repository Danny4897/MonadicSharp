using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace StockComparison;

public sealed class StockContractTests : IClassFixture<StockApiFixture>
{
    private readonly StockApiFixture _api;

    public StockContractTests(StockApiFixture api) => _api = api;

    [Theory]
    [MemberData(nameof(Cases))]
    public void Domain_contract_is_identical(string? sku, int quantity, StockOutcome expected)
    {
        foreach (var key in _api.Implementations)
        {
            var check = _api.App.Services.GetRequiredKeyedService<IStockCheck>(key);
            Assert.Equal(expected, check.Check(sku, quantity));
        }
    }

    public static TheoryData<string?, int, StockOutcome> Cases => new()
    {
        { null, 2, StockOutcome.Invalid },
        { "", 2, StockOutcome.Invalid },
        { " \t", 2, StockOutcome.Invalid },
        { "\u00A0", 2, StockOutcome.Invalid },
        { "MS-42", 0, StockOutcome.Invalid },
        { "MS-42", -1, StockOutcome.Invalid },
        { "UNKNOWN", 0, StockOutcome.Invalid },
        { "UNKNOWN", 1, StockOutcome.NotFound },
        { "UNKNOWN", 6, StockOutcome.NotFound },
        { "ms-42", 1, StockOutcome.NotFound },
        { " MS-42 ", 1, StockOutcome.NotFound },
        { "MS-42", 1, StockOutcome.Success },
        { "MS-42", 4, StockOutcome.Success },
        { "MS-42", 5, StockOutcome.Success },
        { "MS-42", 6, StockOutcome.Conflict },
        { "MS-42", int.MaxValue, StockOutcome.Conflict },
        { "MS-42", int.MinValue, StockOutcome.Invalid }
    };
}
