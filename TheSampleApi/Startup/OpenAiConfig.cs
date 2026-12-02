
using Scalar.AspNetCore;

namespace TheSampleApi.Startup
{
    public static class OpenAiConfig
    {
        public static void AddOPenAiServices(this IServiceCollection services)
        {
            services.AddOpenApi();
        }

        public static void UseOpenApi(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.MapScalarApiReference(options =>
                {
                    options.Title = "The Sample API";
                    options.HideClientButton = true;
                });
            }
        }
    }
}
