using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// HttpClient für MarketDataService — Aspire injiziert die URL automatisch
builder.Services.AddHttpClient("marketdata", client =>
{
    client.BaseAddress = new Uri("http://marketdata");
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Quote für ein Symbol
app.MapGet("/api/quotes/{symbol}", async (string symbol, IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("marketdata");
    var response = await client.GetAsync($"/quotes/{symbol}");
    var content = await response.Content.ReadAsStringAsync();
    return Results.Content(content, "application/json");
});

// Mehrere Symbole
app.MapGet("/api/quotes", async ([FromQuery] string symbols, IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("marketdata");
    var response = await client.GetAsync($"/quotes?symbols={symbols}");
    var content = await response.Content.ReadAsStringAsync();
    return Results.Content(content, "application/json");
});

// Historie
app.MapGet("/api/quotes/{symbol}/history", async (string symbol, IHttpClientFactory factory, int days = 30) =>
{
    var client = factory.CreateClient("marketdata");
    var response = await client.GetAsync($"/quotes/{symbol}/history?days={days}");
    var content = await response.Content.ReadAsStringAsync();
    return Results.Content(content, "application/json");
});

app.MapDefaultEndpoints();

app.Run();