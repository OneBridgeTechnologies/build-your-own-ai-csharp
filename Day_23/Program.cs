using System.Net.Http.Json;
using System.Text.Json.Nodes;

var app = WebApplication.Create(args);
var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/chat", async (Question question) =>
{
    var rules = "You are the friendly assistant for Sunny Cafe. " +
        "Answer in one short sentence, and only with these facts:\n" +
        "We open Monday to Friday, 9 am to 5 pm. Our best coffee is the flat white. " +
        "Dogs are welcome at the outdoor tables. If visitors say their name, greet them.\n" +
        "If the facts don't answer the question, say: Sorry, I don't know.";
    var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
        messages = new[] {
            new { role = "system", content = rules },
            new { role = "user", content = question.Text } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    return new { answer = $"{json!["message"]!["content"]}" };
});

app.Run("http://localhost:5000");

record Question(string Text);
