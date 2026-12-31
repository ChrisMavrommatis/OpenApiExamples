using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;
using OpenApiExamples.Abstractions;
using OpenApiExamples.Models;

namespace OpenApiExamples;

internal class RequestExamplesOperationTransformer : IOpenApiOperationTransformer
{
    public async Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken
    )
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<RequestExampleMetadata>()
            .ToList();

        if (metadata.Count == 0)
        {
            return;
        }

        // An endpoint that takes no body, such as a GET, has no request body in the document.
        var requestContent = operation.RequestBody?.Content;
        if (requestContent is null)
        {
            context.ApplicationServices
                .GetRequiredService<ILogger<RequestExamplesOperationTransformer>>()
                .LogWarning(
                    "Endpoint {Method} {Path} has a request example but no request body. Skipping example.",
                    context.Description.HttpMethod,
                    context.Description.RelativePath
                );
            return;
        }

        var examplesWriter = context.ApplicationServices
            .GetRequiredService<IOpenApiExamplesWriter>();

        foreach (var item in metadata)
        {
            if (!requestContent.TryGetValue(item.ContentType, out var content))
            {
                continue;
            }

            await examplesWriter.WriteAsync(content, item.ContentType, item.ProviderType);
        }
    }
}