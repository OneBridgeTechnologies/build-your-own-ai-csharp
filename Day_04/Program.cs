using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var job = """
    You are the assistant for Sunny Cafe.
    Be friendly. Answer in one or two short sentences.
    Only talk about the cafe. Politely refuse anything else.
    If someone wants to book, ask for their name and the time.
    """;
var history = new JsonArray();
history.Add(new JsonObject { ["role"] = "system", ["content"] = job });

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
