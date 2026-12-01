

using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

public class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
       document.Components??=new OpenApiComponents();
       document.Components.SecuritySchemes ??=new Dictionary<string, IOpenApiSecurityScheme>();
       document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
       {
           Type = SecuritySchemeType.Http,
           Scheme = "bearer",
           BearerFormat = "JWT",
           Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiI1MGZkZDRlMy03NmFiLTQ4ZDMtYjQ1NS0zMzY0NjZiN2Q4NWYiLCJ1bmlxdWVfbmFtZSI6ImNqIiwiZW1haWwiOiJjakBnbWFpbC5jb20iLCJuYmYiOjE3OTYxNDc5NjMsImV4cCI6MTc5NjE0OTc2MywiaWF0IjoxNzk2MTQ3OTYzfQ.eiPG7injqk9nCOpGXB-j1BWBFeQmgXNEndUAPm-yHUw\"",
           In = ParameterLocation.Header
         };
       return Task.CompletedTask;
    }
}