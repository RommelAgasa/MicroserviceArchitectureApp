using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Simulated inventory data
var inventory = new Dictionary<string, int>
{
    { "Laptop", 5 },
    { "Mouse", 10 },
    { "Keyboard", 8 }
};

// Endpoint: GET /check/{item}
app.MapGet("/check/{item}", (string item) =>
{
    if (inventory.TryGetValue(item, out int stock))
        return Results.Ok(new { Item = item, InStock = stock });
    else
        return Results.NotFound(new { Message = $"Item '{item}' not found." });
});

app.Run("http://localhost:5001");
