using Scalar.AspNetCore;
using TheSampleApi.Startup;
var builder = WebApplication.CreateBuilder(args);

builder.AddDependencies();

var app = builder.Build();

app.UseOpenApi();
app.UseHttpsRedirection();

app.MapGet("/", () => "Hello World!");

app.Run();
