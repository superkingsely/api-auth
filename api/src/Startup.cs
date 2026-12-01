

public static class Startup
{
    public static void ConfigureAppServices(this IServiceCollection services, IConfiguration configuration)
    {
       services.AddInfrastructureServices(configuration);
    }

    public static void ConfigureAppPipeline(this IApplicationBuilder app, IWebHostEnvironment env)
    {
       
    }
}