using Ecommerce_Website_Backend.Configuration;

namespace Ecommerce_Website_Backend.Extensions
{
    public static class CorsExtensions
    {
        public static IServiceCollection AddCorsPolicies(this IServiceCollection services, IConfiguration configuration)
        {
            var corsOptions = configuration
                .GetSection(CorsOptions.SectionName)
                .Get<CorsOptions>()
                ?? throw new InvalidOperationException("Cors configuration is missing.");
            
            // Clear message instead of a vague CORS error in the browser.
            if (corsOptions.AllowedOrigins is not { Length: > 0 })
                throw new InvalidOperationException(
                    "Cors:AllowedOrigins is empty. Set it in appsettings.{Environment}.json " +
                    "or via the Cors__AllowedOrigins__0 environment variable.");

            services.AddCors(options =>
            {
                options.AddPolicy(corsOptions.PolicyName, policy =>
                {
                    policy.WithOrigins(corsOptions.AllowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()
                        .SetIsOriginAllowedToAllowWildcardSubdomains();
                });
            });

            services.AddSingleton(corsOptions);

            return services;
        }
    }
}
