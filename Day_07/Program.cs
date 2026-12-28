using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var message = File.ReadAllText("message.txt");
var text = new { type = "string" };
var form = new { type = "object",
    properties = new { name = text, phone = text, day = text, people = new { type = "integer" } },
    required = new[] { "name", "phone", "day", "people" } };

var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
    format = form, options = new { temperature = 0 }, messages = new[] { new { role = "user",
    content = "Read this message and fill in name, phone, day and people:\n" + message } } });
var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
var data = JsonNode.Parse($"{json!["message"]!["content"]}")!;

Console.WriteLine($"Name:   {data["name"]}");
Console.WriteLine($"Phone:  {data["phone"]}");
Console.WriteLine($"Day:    {data["day"]}");
Console.WriteLine($"People: {data["people"]}");
File.AppendAllText("bookings.csv",
    $"{data["name"]},{data["phone"]},{data["day"]},{data["people"]}\n");
