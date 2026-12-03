namespace StockComparison;

public static partial class StockApplication
{
    public static WebApplication Build(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddKeyedSingleton<IStockCheck, CSharpStockCheck>("csharp");
        builder.Services.AddKeyedSingleton<IStockCheck, MonadicStockCheck>("monadicsharp");
        RegisterKlexir(builder.Services);
        var app = builder.Build();

        app.MapGet("/", () => Results.Ok(new
        {
            service = "Stock comparison",
            routes = new[] { "csharp", "monadicsharp", "klexir" }
                .Where(key => app.Services.GetRequiredService<IServiceProviderIsKeyedService>()
                    .IsKeyedService(typeof(IStockCheck), key))
                .Select(key => $"/stock/{key}")
        }));

        foreach (var key in new[] { "csharp", "monadicsharp", "klexir" })
        {
            if (!app.Services.GetRequiredService<IServiceProviderIsKeyedService>()
                    .IsKeyedService(typeof(IStockCheck), key))
                continue;

            app.MapPost($"/stock/{key}", (StockRequest request, HttpContext context) =>
            {
                var implementation = context.RequestServices.GetRequiredKeyedService<IStockCheck>(key);
                return StockHttp.ToResponse(implementation.Check(request.Sku, request.Quantity));
            });
        }

        return app;
    }

    // Implemented by the adapter once that project is referenced.
    static partial void RegisterKlexir(IServiceCollection services);
}
