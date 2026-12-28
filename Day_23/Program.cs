using System.Net.Http.Json;
using System.Text.Json.Nodes;

var app = WebApplication.Create(args);
var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/chat", async (Question question) =>
{
    var rules = "You are the friendly assistant for Sunny Cafe. Keep answers short.";
    var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
        messages = new[] {
            new { role = "system", content = rules },
            new { role = "user", content = question.Text } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    return new { answer = $"{json!["message"]!["content"]}" };
});

app.Run("http://localhost:5000");

record Question(string Text);
