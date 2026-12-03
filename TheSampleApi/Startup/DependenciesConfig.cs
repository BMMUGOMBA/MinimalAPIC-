using TheSampleApi.Data;
using TheSampleApi.HealthChecks;
namespace TheSampleApi.Startup;

public static class DependenciesConfig
 {
        public static void AddDependencies(this WebApplicationBuilder builder)
        {
            // Add your dependencies here
            builder.Services.AddOPenAiServices();
            builder.Services.AddCorsServices();
            builder.Services.AddAllHealthChecks();
            builder.Services.AddTransient<CourseData>();
            
        }
}
