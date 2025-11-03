using ASP.NETCoreWithSPA.Extensions;

namespace ASP.NETCoreWithSPA;

public class Startup
{
    private const string MyAllowSpecificOrigins = "CorsPolicy";

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        var origins = Configuration.GetSection("CORS:Origins").Get<string[]>() ?? Array.Empty<string>();
        var headers = Configuration.GetSection("CORS:Headers").Get<string[]>() ?? Array.Empty<string>();
        var methods = Configuration.GetSection("CORS:Methods").Get<string[]>() ?? Array.Empty<string>();

        services.AddCORS(MyAllowSpecificOrigins, origins, headers, methods);

        services.AddControllersWithViews();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors(MyAllowSpecificOrigins);
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        });
        
        app.UseSpa(spa =>
        {
            spa.Options.SourcePath = "ClientApp";
    
            if (env.IsDevelopment())
            {
                spa.UseProxyToSpaDevelopmentServer("http://localhost:3000");
            }
        });
    }
}