using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace StockComparison;

public sealed class StockApiFixture : IAsyncLifetime
{
    public WebApplication App { get; private set; } = null!;
    public HttpClient Client { get; private set; } = null!;
    public string[] Implementations { get; private set; } = [];

    public async Task InitializeAsync()
    {
        App = StockApplication.Build(["--urls", "http://127.0.0.1:0", "--environment", "Production"]);
        await App.StartAsync();

        var services = App.Services.GetRequiredService<IServiceProviderIsKeyedService>();
        Implementations = new[] { "csharp", "monadicsharp", "klexir" }
            .Where(key => services.IsKeyedService(typeof(IStockCheck), key))
            .ToArray();
        Assert.Contains("csharp", Implementations);
        Assert.Contains("monadicsharp", Implementations);
#if ENABLE_KLEXIR
        Assert.Contains("klexir", Implementations);
#else
        Assert.DoesNotContain("klexir", Implementations);
#endif

        var addresses = App.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>();
        Client = new HttpClient { BaseAddress = new Uri(addresses!.Addresses.Single()) };
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await App.DisposeAsync();
    }
}

public sealed class StockApiTests : IClassFixture<StockApiFixture>
{
    private readonly StockApiFixture _api;

    public StockApiTests(StockApiFixture api) => _api = api;

    [Theory]
    [InlineData("MS-42", 1, HttpStatusCode.OK, "success")]
    [InlineData("MS-42", 4, HttpStatusCode.OK, "success")]
    [InlineData("MS-42", 5, HttpStatusCode.OK, "success")]
    [InlineData("MS-42", 6, HttpStatusCode.Conflict, "conflict")]
    [InlineData("UNKNOWN", 6, HttpStatusCode.NotFound, "not_found")]
    [InlineData("MS-42 ", 1, HttpStatusCode.NotFound, "not_found")]
    [InlineData("ms-42", 1, HttpStatusCode.NotFound, "not_found")]
    [InlineData("", 1, HttpStatusCode.BadRequest, "invalid")]
    [InlineData(null, 1, HttpStatusCode.BadRequest, "invalid")]
    [InlineData("UNKNOWN", 0, HttpStatusCode.BadRequest, "invalid")]
    public async Task Wire_status_and_body_are_identical(string? sku, int quantity, HttpStatusCode expected, string outcome)
    {
        foreach (var key in _api.Implementations)
        {
            using var response = await _api.Client.PostAsJsonAsync($"/stock/{key}", new { sku, quantity });
            Assert.Equal(expected, response.StatusCode);
            Assert.Equal($"{{\"outcome\":\"{outcome}\"}}", await response.Content.ReadAsStringAsync());
        }
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"sku\":\"MS-42\",\"quantity\":\"invalid\"}")]
    [InlineData("{\"sku\":\"MS-42\"}")]
    [InlineData("{\"sku\":\"MS-42\",\"quantity\":2147483648}")]
    public async Task Malformed_json_is_not_a_domain_invalid_response(string rawJson)
    {
        foreach (var key in _api.Implementations)
        {
            using var body = new StringContent(rawJson, Encoding.UTF8, "application/json");
            using var response = await _api.Client.PostAsync($"/stock/{key}", body);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.DoesNotContain("\"outcome\"", await response.Content.ReadAsStringAsync());
        }
    }

    [Fact]
    public async Task Service_discovery_lists_only_registered_implementations()
    {
        using var response = await _api.Client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(_api.Implementations.Select(key => $"/stock/{key}"),
            json.RootElement.GetProperty("routes").EnumerateArray().Select(route => route.GetString()));
    }
}
