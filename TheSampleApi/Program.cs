using Scalar.AspNetCore;
using TheSampleApi.Startup;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOPenAiServices();

var app = builder.Build();

app.UseOpenApi();
app.UseHttpsRedirection();

app.MapGet("/", () => "Hello World!");

app.Run();
