using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var text = new { type = "string" };
var number = new { type = "number" };
var item = new { type = "object", required = new[] { "name", "quantity", "price" },
    properties = new { name = text, quantity = number, price = number } };
var form = new { type = "object", required = new[] { "total", "items" },
    properties = new { total = number, items = new { type = "array", items = item } } };

var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
    format = form, options = new { temperature = 0 }, messages = new[] { new { role = "user",
    content = "Copy the items and the total from this invoice:\n" + File.ReadAllText("invoice.txt") } } });
var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
var data = JsonNode.Parse($"{json!["message"]!["content"]}")!;

var sum = 0m;
foreach (var i in data["items"]!.AsArray())
{
    var cost = (decimal)i!["quantity"]! * (decimal)i["price"]!;
    sum += cost;
    Console.WriteLine($"{i["name"],-14}{i["quantity"],3} x ${i["price"],-4} = ${cost}");
}
Console.WriteLine(sum == (decimal)data["total"]! ? $"Total ${sum}: correct" : "Please check this invoice!");
