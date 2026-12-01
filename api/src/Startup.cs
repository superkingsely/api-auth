

public static class Startup
{
    public static void ConfigureAppServices(this IServiceCollection services, IConfiguration configuration)
    {
       services.AddInfrastructureServices(configuration);
       services.AddSingleton<JwtService>();
       services.AddAuthentication(options =>
       {
           options.DefaultAuthenticateScheme = "JwtBearer";
   
       }).AddJwtBearer(options =>
       {
           options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidIssuer = configuration["Jwt:Issuer"],
               ValidateAudience = true,
               ValidAudience = configuration["Jwt:Audience"],
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,
               IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? "default_secret_key")),
               ClockSkew = TimeSpan.Zero // Optional: Set clock skew to zero for immediate expiration
           };
       });
    }

    public static void ConfigureAppPipeline(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();

    }
}