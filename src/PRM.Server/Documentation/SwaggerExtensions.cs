using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace PRM.Server.Documentation;

internal static class SwaggerExtensions
{
    private const string SecuritySchemeId = "Bearer";
    private const string ApiTitle = "PRM API";
    private const string ApiVersion = "v1";

    public static IServiceCollection AddPrmSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(ApiVersion, new OpenApiInfo
            {
                Title = ApiTitle,
                Version = ApiVersion,
                Description = "Project & Resource Management — Server API",
            });

            options.AddSecurityDefinition(SecuritySchemeId, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste only the JWT token (without the 'Bearer ' prefix).",
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = SecuritySchemeId,
                        },
                    },
                    Array.Empty<string>()
                },
            });
        });

        return services;
    }
}
