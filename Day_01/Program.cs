using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };

while (true)
{
    Console.Write("You: ");
    var question = new { role = "user", content = Console.ReadLine() };

    var res = await ai.PostAsJsonAsync("/api/chat",
        new { model = "llama3.2", messages = new[] { question }, stream = false });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    Console.WriteLine($"Bot: {json!["message"]!["content"]}");
}
