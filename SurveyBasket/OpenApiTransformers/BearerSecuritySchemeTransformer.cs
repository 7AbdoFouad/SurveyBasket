using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace SurveyBasket.OpenApiTransformers;


internal sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();
        if (authenticationSchemes.Any(authScheme => authScheme.Name == JwtBearerDefaults.AuthenticationScheme))
        {
            // Add the security scheme at the document level
            var securitySchemes = new Dictionary<string, IOpenApiSecurityScheme>
            {
                ["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer", // "bearer" refers to the header name here
                    In = ParameterLocation.Header,
                    BearerFormat = "JWT"
                }
            };
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes = securitySchemes;

            // Apply it as a requirement for all operations
            foreach (var operation in document.Paths.Values.SelectMany(path => path.Operations!))
            {
                operation.Value.Security ??= [];
                operation.Value.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            }
        }
    }
}//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.OpenApi;
//using Microsoft.OpenApi;

//namespace SurveyBasket.OpenApiTransformers;

//public sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider)
//    : IOpenApiDocumentTransformer
//{
//    public async Task TransformAsync(
//        OpenApiDocument document,
//        OpenApiDocumentTransformerContext context,
//        CancellationToken cancellationToken)
//    {
//        var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();
//        if (!authenticationSchemes.Any(authScheme => authScheme.Name == JwtBearerDefaults.AuthenticationScheme))
//        {
//            return;
//        }

//        document.Components ??= new OpenApiComponents();
//        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

//        if (!document.Components.SecuritySchemes.ContainsKey("Bearer"))
//        {
//            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
//            {
//                Type = SecuritySchemeType.Http,
//                Scheme = "bearer",
//                In = ParameterLocation.Header,
//                BearerFormat = "JWT",
//            };
//        }
//    }
//}

//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.OpenApi;
//using Microsoft.OpenApi;

//namespace SurveyBasket.OpenApiTransformers;

//public sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider)
//    : IOpenApiDocumentTransformer
//{
//    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
//    {
//        var schemes = await authenticationSchemeProvider.GetAllSchemesAsync();
//        if (!schemes.Any(s => s.Name == JwtBearerDefaults.AuthenticationScheme))
//            return;

//        document.Components ??= new OpenApiComponents();
//        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

//        const string SchemeKey = "Bearer";

//        if (!document.Components.SecuritySchemes.ContainsKey(SchemeKey))
//        {
//            document.Components.SecuritySchemes[SchemeKey] = new OpenApiSecurityScheme
//            {
//                Type = SecuritySchemeType.Http,
//                Scheme = "bearer",
//                BearerFormat = "JWT",
//                In = ParameterLocation.Header,
//            };
//        }

//        // Global application → lock on EVERY endpoint
//        var requirement = new OpenApiSecurityRequirement
//        {
//            [new OpenApiSecuritySchemeReference(SchemeKey, document)] = []
//        };

//        document.Security ??= [];
//        document.Security.Clear();
//        document.Security.Add(requirement);
//    }
//}
