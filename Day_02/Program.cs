using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var history = new JsonArray();

while (true)
{
    Console.Write("You: ");
    history.Add(new JsonObject { ["role"] = "user", ["content"] = Console.ReadLine() });

    var res = await ai.PostAsJsonAsync("/api/chat",
        new { model = "llama3.2", messages = history, stream = false });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    history.Add(json!["message"]!.DeepClone());
    Console.WriteLine($"Bot: {json!["message"]!["content"]}");
}
