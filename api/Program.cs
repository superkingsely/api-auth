
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi(options=>options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
    builder.Services.AddControllers();
    builder.Services.ConfigureAppServices(builder.Configuration);

    var app = builder.Build();

    app.MapOpenApi();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "CJ API V1");
    });
    app.MapScalarApiReference();

    app.UseHttpsRedirection();
    app.ConfigureAppPipeline();
    app.MapControllers();


    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred program.cs-log: {ex.Message}");
}


