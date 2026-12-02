namespace TheSampleApi.Endpoints
{
    public static class RootEndpoint
    {
        public static void AddRootEndpoints(this WebApplication app)
        {
            app.MapGet("/", () => "Hello World!");
        }
    }
}