using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using UnitConversion.Api.Security;

namespace UnitConversion.Api.OpenApi;

/// <summary>
/// Adds an <c>X-Api-Key</c> security scheme + global requirement to the generated OpenAPI
/// document so that Swagger UI (and any other client reading the document) renders an
/// <em>Authorize</em> button that prompts for the key.
/// </summary>
internal sealed class ApiKeySecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    private const string _schemeId = "ApiKey";

    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>(StringComparer.Ordinal);
        document.Components.SecuritySchemes[_schemeId] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = ApiKeyOptions.HeaderName,
            Description = $"API key passed via the {ApiKeyOptions.HeaderName} request header.",
        };

        var requirement = new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(_schemeId, document)] = [],
        };

        document.Security ??= [];
        document.Security.Add(requirement);

        return Task.CompletedTask;
    }
}
