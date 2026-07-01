using BeerCounter.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBeerCounterServices(builder.Configuration);

var app = builder.Build();

app.MapGet("/", () => "BeerCounter API is running");

app.UseAuthentication();
app.UseAuthorization();

app.MapBeerCounterEndpoints();

app.Run();