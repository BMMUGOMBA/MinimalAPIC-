using Scalar.AspNetCore;
using TheSampleApi.Startup;
using TheSampleApi.Endpoints;
using System.ComponentModel;
var builder = WebApplication.CreateBuilder(args);

builder.AddDependencies();

var app = builder.Build();

app.UseOpenApi();
app.UseHttpsRedirection();
app.ApplyCorsConfig();
app.MapAllHealthChecks();
app.AddRootEndpoints();
app.AddCourseEndpoints();
app.Run();
