using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using UnitConversion.Api.Contracts.V1;
using UnitConversion.IntegrationTests.Infrastructure;

namespace UnitConversion.IntegrationTests.Endpoints;

public class ConversionsEndpointTests : IClassFixture<UnitConversionApiFactory>
{
    private readonly UnitConversionApiFactory _factory;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public ConversionsEndpointTests(UnitConversionApiFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateAuthenticatedClient() => _factory.CreateClient().WithApiKey();

    [Theory]
    [InlineData(100, "c", "f", 212)]
    [InlineData(0, "c", "k", 273.15)]
    [InlineData(1, "km", "m", 1000)]
    [InlineData(1, "mi", "km", 1.609344)]
    [InlineData(10, "kg", "lb", 22.0462262184878)]
    public async Task Post_Convert_ReturnsExpectedResult(double value, string from, string to, double expected)
    {
        using var client = CreateAuthenticatedClient();
        var payload = new { value, fromUnit = from, toUnit = to };

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert", payload);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ConvertResponse>(JsonOptions);
        body.ShouldNotBeNull();
        body!.ConvertedValue.ShouldBe(expected, tolerance: 1e-6);
        body.FromUnit.ShouldBe(from);
        body.ToUnit.ShouldBe(to);
    }

    [Fact]
    public async Task Post_Convert_AcceptsAliases()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "kilometer", toUnit = "meters" });

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ConvertResponse>(JsonOptions);
        body!.ConvertedValue.ShouldBe(1000, tolerance: 1e-9);
        body.FromUnit.ShouldBe("km");
        body.ToUnit.ShouldBe("m");
    }

    [Fact]
    public async Task Post_Convert_IncompatibleUnits_ReturnsProblemDetails400()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "m", toUnit = "kg" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadAsStringAsync();
        problem.ShouldContain("Incompatible units");
    }

    [Fact]
    public async Task Post_Convert_UnknownUnit_Returns400()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "m", toUnit = "smoot" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadAsStringAsync();
        problem.ShouldContain("not supported");
    }

    [Fact]
    public async Task Post_Convert_NaNValue_FailsValidation()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = "NaN", fromUnit = "m", toUnit = "ft" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_Convert_MissingUnits_FailsValidation()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "", toUnit = "" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_Categories_ReturnsConfiguredCategories()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/v1/conversions/categories");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<CategoryResponse>>(JsonOptions);
        body.ShouldNotBeNull();
        body!.Select(c => c.Name).ShouldContain("length");
        body.Select(c => c.Name).ShouldContain("temperature");
        body.Select(c => c.Name).ShouldContain("mass");
        body.First(c => c.Name == "length").Units.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Get_Units_FilteredByCategory_ReturnsOnlyMatchingUnits()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/v1/conversions/units?category=mass");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<UnitDto>>(JsonOptions);
        body.ShouldNotBeNull();
        body!.ShouldAllBe(u => u.Category == "mass");
        body.Select(u => u.Code).ShouldContain("kg");
        body.Select(u => u.Code).ShouldContain("lb");
    }

    [Fact]
    public async Task Get_Units_UnknownCategory_ReturnsEmptyList()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/v1/conversions/units?category=does-not-exist");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<UnitDto>>(JsonOptions);
        body.ShouldNotBeNull();
        body!.ShouldBeEmpty();
    }

    [Fact]
    public async Task Get_Health_ReturnsHealthy()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldBe("Healthy");
    }

    [Fact]
    public async Task Response_IncludesCorrelationIdHeader()
    {
        using var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/v1/conversions/categories");

        response.Headers.Contains("X-Correlation-ID").ShouldBeTrue();
    }

    [Fact]
    public async Task Request_WithIncomingCorrelationIdHeader_IsEchoedBack()
    {
        using var client = CreateAuthenticatedClient();
        var expected = Guid.NewGuid().ToString("N");

        using var message = new HttpRequestMessage(HttpMethod.Get, "/api/v1/conversions/categories");
        message.Headers.Add("X-Correlation-ID", expected);

        var response = await client.SendAsync(message);

        response.Headers.GetValues("X-Correlation-ID").ShouldContain(expected);
    }
}
