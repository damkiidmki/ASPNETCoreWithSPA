namespace ASP.NETCoreWithSPA.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCORS(this IServiceCollection services, 
        string policyName, 
        string[] origins, 
        string[] headers, 
        string[] methods)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(policyName, corsBuilder =>
            {
                if (origins.Contains("*"))
                    corsBuilder.AllowAnyOrigin();
                else
                    corsBuilder.WithOrigins(origins);

                if (headers.Contains("*"))
                    corsBuilder.AllowAnyHeader();
                else
                    corsBuilder.WithHeaders(headers);

                if (methods.Contains("*"))
                    corsBuilder.AllowAnyMethod();
                else
                    corsBuilder.WithMethods(methods);
                corsBuilder.AllowCredentials();
            });
        });

        return services;
    }
}