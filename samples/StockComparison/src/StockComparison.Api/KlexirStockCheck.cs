using Klexir.Lang;
using MonadicSharp;

namespace StockComparison;

public sealed class KlexirStockCheck : IStockCheck
{
    private static readonly IKlexirPlugin[] HostPrimitives = [new StringPrimitives()];
    private readonly Evaluator _evaluator = new();
    private readonly KlexirValue _handler;

    public KlexirStockCheck()
    {
        using var stream = typeof(KlexirStockCheck).Assembly.GetManifestResourceStream("StockComparison.StockCheck.klx")
            ?? throw new InvalidOperationException("The embedded Klexir stock program is missing.");
        using var reader = new StreamReader(stream);
        var tokens = Require(new Lexer(reader.ReadToEnd()).Tokenize(), "lex");
        var ast = Require(new Parser(tokens).ParseProgram(), "parse");
        var typed = Require(new TypeChecker().Check(ast, HostPrimitives), "type-check");
        _handler = Require(_evaluator.EvaluateAsync(typed, HostPrimitives).GetAwaiter().GetResult(), "evaluate");
    }

    public StockOutcome Check(string? sku, int quantity)
    {
        // Klexir String cannot represent null. Empty text represents an absent JSON SKU.
        // Non-null strings cross the boundary unmodified, including whitespace.
        var partial = Apply(_handler, new StringValue(sku ?? string.Empty));
        return Apply(partial, new IntValue(quantity)) switch
        {
            OkValue { Value: IntValue } => StockOutcome.Success,
            ErrValue { Value: UnionValue { VariantName: "Invalid" } } => StockOutcome.Invalid,
            ErrValue { Value: UnionValue { VariantName: "NotFound" } } => StockOutcome.NotFound,
            ErrValue { Value: UnionValue { VariantName: "Conflict" } } => StockOutcome.Conflict,
            _ => throw new InvalidOperationException("Klexir returned an unexpected stock outcome.")
        };
    }

    private KlexirValue Apply(KlexirValue function, KlexirValue argument) =>
        Require(_evaluator.ApplyAsync(function, argument).GetAwaiter().GetResult(), "apply");

    private static T Require<T>(Result<T> result, string stage) =>
        result.IsSuccess ? result.Value : throw new InvalidOperationException($"Klexir {stage}: {result.Error.Message}");

    private sealed class StringPrimitives : IKlexirPlugin
    {
        public string Name => "stock-host-strings";
        public IReadOnlyList<OpaqueType> Types => [];
        public IReadOnlyList<KlexirNativeFunctionDef> Functions { get; } =
        [
            new("isBlank", new FunctionType(KlexirType.String, KlexirType.Bool), args =>
                Task.FromResult(Result<KlexirValue>.Success(
                    new BoolValue(string.IsNullOrWhiteSpace(((StringValue)args[0]).Value)))))
        ];
    }
}

public static partial class StockApplication
{
    static partial void RegisterKlexir(IServiceCollection services) =>
        services.AddKeyedSingleton<IStockCheck, KlexirStockCheck>("klexir");
}
