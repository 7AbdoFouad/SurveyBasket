//using Microsoft.AspNetCore.Mvc.ApiExplorer;
//using Microsoft.OpenApi;
//using Swashbuckle.AspNetCore.SwaggerGen;
//using System.Text.Json;
//using System.Text.Json.Nodes;

//namespace SurveyBasket.Swagger;

//public class SwaggerDefaultValues : IOperationFilter
//{
//    public void Apply(OpenApiOperation operation, OperationFilterContext context)
//    {
//        var apiDescription = context.ApiDescription;

//        operation.Deprecated |= apiDescription.IsDeprecated();

//        if (operation.Parameters == null)
//        {
//            return;
//        }

//        foreach (var parameter in operation.Parameters)
//        {
//            var description = apiDescription.ParameterDescriptions
//                .First(p => p.Name == parameter.Name);

//            parameter.Description ??= description.ModelMetadata.Description;

//            if (parameter.Schema.Default is null && description.DefaultValue is not null)
//            {
//                var json = JsonSerializer.Serialize(
//                    description.DefaultValue,
//                    description.ModelMetadata!.ModelType);

//                // Cast to concrete type since IOpenApiSchema.Default is read-only
//                if (parameter.Schema is OpenApiSchema schema)
//                {
//                    schema.Default = JsonNode.Parse(json);
//                }
//            }

//            // Cast to concrete type since IOpenApiParameter.Required is read-only
//            if (parameter is OpenApiParameter openApiParameter)
//            {
//                openApiParameter.Required |= description.IsRequired;
//            }
//        }
//    }
//}
