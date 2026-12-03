using TheSampleApi.HealthChecks;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;

namespace TheSampleApi.Startup;

public static class HealthCheckConfig
{
    public static void AddAllHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<HealthyHealthCheck>("healthy_check")
            .AddCheck<DegradedHealthCheck>("degraded_check")
            .AddCheck<UnhealthyHealthCheck>("unhealthy_check")
            .AddCheck<RandomHealthCheck>("random_check");
    }

    public static void MapAllHealthChecks(this WebApplication app)
    {
      app.MapHealthChecks("health");
      app.MapHealthChecks("health/healthy", new HealthCheckOptions
        {
            Predicate = check => check.Name == "healthy_check"
        });
      app.MapHealthChecks("health/degraded", new HealthCheckOptions
        {
            Predicate = check => check.Name == "degraded_check"
        });
      app.MapHealthChecks("health/unhealthy", new HealthCheckOptions
        {
            Predicate = check => check.Name == "unhealthy_check"
        });
       app.MapHealthChecks("health/random", new HealthCheckOptions
        {
            Predicate = check => check.Name == "random_check"
        });

        app.MapHealthChecks("health/ui", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapHealthChecks("health/ui/healthy", new HealthCheckOptions
        {
            Predicate = check => check.Name == "healthy_check",
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
      app.MapHealthChecks("health/ui/degraded", new HealthCheckOptions
        {
            Predicate = check => check.Name == "degraded_check",    
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
      app.MapHealthChecks("health/ui/unhealthy", new HealthCheckOptions
        {
            Predicate = check => check.Name == "unhealthy_check",
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
       app.MapHealthChecks("health/ui/random", new HealthCheckOptions
        {
            Predicate = check => check.Name == "random_check",
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

    }
}