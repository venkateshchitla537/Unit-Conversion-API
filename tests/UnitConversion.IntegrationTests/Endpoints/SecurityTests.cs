using System.Net;
using System.Net.Http.Json;
using UnitConversion.IntegrationTests.Infrastructure;

namespace UnitConversion.IntegrationTests.Endpoints;

/// <summary>
/// Security regression tests: authentication, authorization, and response headers.
/// </summary>
public class SecurityTests : IClassFixture<UnitConversionApiFactory>
{
    private readonly UnitConversionApiFactory _factory;

    public SecurityTests(UnitConversionApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Convert_WithoutApiKey_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "m", toUnit = "ft" });

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Convert_WithInvalidApiKey_Returns401()
    {
        using var client = _factory.CreateClient().WithApiKey("totally-bogus-key");

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "m", toUnit = "ft" });

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Categories_WithoutApiKey_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/conversions/categories");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Health_DoesNotRequireApiKey()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("X-Content-Type-Options", "nosniff")]
    [InlineData("X-Frame-Options", "DENY")]
    [InlineData("Referrer-Policy", "no-referrer")]
    [InlineData("Cross-Origin-Opener-Policy", "same-origin")]
    [InlineData("Cross-Origin-Resource-Policy", "same-origin")]
    public async Task Response_IncludesSecurityHeader(string header, string expectedValue)
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        var values = GetHeaderValues(response, header);
        values.ShouldNotBeEmpty($"Expected header '{header}' to be present");
        values.ShouldContain(expectedValue);
    }

    [Fact]
    public async Task Response_IncludesContentSecurityPolicyHeader()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        var values = GetHeaderValues(response, "Content-Security-Policy");
        values.ShouldNotBeEmpty();
        values.First().ShouldContain("default-src 'none'");
    }

    [Fact]
    public async Task Response_DoesNotLeakServerHeader()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        GetHeaderValues(response, "Server").ShouldBeEmpty();
    }

    [Fact]
    public async Task Convert_FailedAuth_ReturnsWwwAuthenticateHeader()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/conversions/convert",
            new { value = 1, fromUnit = "m", toUnit = "ft" });

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        response.Headers.WwwAuthenticate.ShouldNotBeEmpty();
    }

    private static IReadOnlyList<string> GetHeaderValues(HttpResponseMessage response, string name)
    {
        var values = new List<string>();
        if (response.Headers.TryGetValues(name, out var msgValues))
        {
            values.AddRange(msgValues);
        }
        if (response.Content?.Headers is { } contentHeaders && contentHeaders.TryGetValues(name, out var contentValues))
        {
            values.AddRange(contentValues);
        }
        return values;
    }
}
