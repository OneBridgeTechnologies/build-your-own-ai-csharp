using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var tools = JsonNode.Parse(File.ReadAllText("tools.json"));
var messages = new JsonArray();
Console.Write("You: ");
messages.Add(new JsonObject { ["role"] = "user", ["content"] = Console.ReadLine() });

while (true)
{
    var res = await ai.PostAsJsonAsync("/api/chat",
        new { model = "llama3.2", messages, tools, stream = false });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    var message = json!["message"]!.DeepClone();
    messages.Add(message);

    if (message["tool_calls"] is null)
    {
        Console.WriteLine($"Bot: {message["content"]}");
        break;
    }

    Console.WriteLine("(the bot asks your code for the date)");
    var date = DateTime.Now.ToString("dddd, d MMMM yyyy");
    messages.Add(new JsonObject {
        ["role"] = "tool", ["tool_name"] = "get_date", ["content"] = date });
}
