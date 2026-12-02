namespace TheSampleApi.Startup
{
    public static class DependenciesConfig
    {
        public static void AddDependencies(this WebApplicationBuilder builder)
        {
            // Add your dependencies here
            builder.Services.AddOPenAiServices();
        }
    }
}