using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace SurveyBasket.OpenApiTransformers;

public sealed class DefaultValuesOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var apiDescription = context.Description;
        if (apiDescription.IsDeprecated())
        {
            operation.Deprecated = true;
        }

        if (operation.Parameters is null || !operation.Parameters.Any())
        {
            return Task.CompletedTask;
        }

        foreach (var parameter in operation.Parameters)
        {
            var paramDesc = apiDescription.ParameterDescriptions
                .FirstOrDefault(p => p.Name == parameter.Name && p.Source.Id == "Query" || p.Source.Id == "Header" || p.Source.Id == "Path");

            if (paramDesc is null)
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(parameter.Description) && !string.IsNullOrWhiteSpace(paramDesc.ModelMetadata.Description))
            {
                parameter.Description = paramDesc.ModelMetadata.Description;
            }
            if (parameter.Schema is OpenApiSchema schema && schema.Default is null && paramDesc.DefaultValue is not null)
            {
                try
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(
                        paramDesc.DefaultValue,
                        paramDesc.ModelMetadata.ModelType ?? paramDesc.DefaultValue.GetType());

                    schema.Default = System.Text.Json.Nodes.JsonNode.Parse(json);
                }
                catch
                {
                }
            }

            if (paramDesc.IsRequired && parameter is OpenApiParameter openApiParameter)
            {
                openApiParameter.Required = true;
            }
        }

        return Task.CompletedTask;
    }
}