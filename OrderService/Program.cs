using System;
using System.Net.Http;
using System.Net.Http.Json; 
using System.Threading.Tasks;

Console.WriteLine("=== Order Service Started ===");

var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5001") };

Console.Write("Enter item to order: ");
string? item = Console.ReadLine();

var response = await httpClient.GetAsync($"/check/{item}");

if (response.IsSuccessStatusCode)
{
    var result = await response.Content.ReadFromJsonAsync<ItemStock>();
    
    if (result != null && result.InStock > 0)
        Console.WriteLine($"✅ Order confirmed! {result.InStock} '{result.Item}' left in stock.");
    else
        Console.WriteLine("❌ Out of stock!");
}
else
{
    Console.WriteLine("❌ Item not found in inventory.");
}