

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

public static class Startup
{
    public static void ConfigureAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructureServices(configuration);
        services.AddSingleton<JwtService>();
        services.AddAuthentication(options =>
  {
      options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;
      options.DefaultChallengeScheme =
          JwtBearerDefaults.AuthenticationScheme;
  })
  .AddJwtBearer(options =>
  {
      options.TokenValidationParameters = new TokenValidationParameters
      {
          ValidateIssuer = false,
        //   ValidIssuer = configuration["Jwt:Issuer"],

          ValidateAudience = false,
        //   ValidAudience = configuration["Jwt:Audience"],

          ValidateLifetime = true,

          ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(
              Encoding.UTF8.GetBytes(
                  configuration["Jwt:Key"]!
              )
          ),

          ClockSkew = TimeSpan.Zero
      };
  });
    }

    public static void ConfigureAppPipeline(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();

    }
}