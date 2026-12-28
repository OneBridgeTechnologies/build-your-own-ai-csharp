using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var file = "history.json";
var history = File.Exists(file)
    ? JsonNode.Parse(File.ReadAllText(file))!.AsArray()
    : new JsonArray();

while (true)
{
    Console.Write("You: ");
    var question = Console.ReadLine();
    if (question == "new") { history.Clear(); File.Delete(file); continue; }
    history.Add(new JsonObject { ["role"] = "user", ["content"] = question });

    var res = await ai.PostAsJsonAsync("/api/chat",
        new { model = "llama3.2", messages = history, stream = false });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    history.Add(json!["message"]!.DeepClone());
    File.WriteAllText(file, history.ToJsonString());
    Console.WriteLine($"Bot: {json!["message"]!["content"]}");
}
