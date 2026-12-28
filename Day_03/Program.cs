using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var policy = File.ReadAllText("policy.txt");
var history = new JsonArray();
history.Add(new JsonObject { ["role"] = "system", ["content"] =
    "Answer only from this text. If the answer is not there, say you don't know.\n" + policy });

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
