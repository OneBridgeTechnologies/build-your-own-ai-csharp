using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

var app = WebApplication.Create(args);
var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var chats = new ConcurrentDictionary<string, JsonArray>();
var rules = "You are the friendly assistant for Sunny Cafe. " +
    "Answer in one short sentence, and only with these facts:\n" +
    "We open Monday to Friday, 9 am to 5 pm. Our best coffee is the flat white. " +
    "Dogs are welcome at the outdoor tables. If visitors say their name, greet them.\n" +
    "If the facts don't answer the question, say: Sorry, I don't know.";

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/chat", async (Question question, HttpContext web) =>
{
    var id = web.Request.Cookies["visitor"] ?? Guid.NewGuid().ToString();
    web.Response.Cookies.Append("visitor", id, new CookieOptions { HttpOnly = true });

    var history = chats.GetOrAdd(id, _ => new JsonArray(
        new JsonObject { ["role"] = "system", ["content"] = rules }));
    history.Add(new JsonObject { ["role"] = "user", ["content"] = question.Text });

    var res = await ai.PostAsJsonAsync("/api/chat",
        new { model = "llama3.2", messages = history, stream = false });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    history.Add(json!["message"]!.DeepClone());
    return new { answer = $"{json!["message"]!["content"]}" };
});

app.Run("http://localhost:5000");

record Question(string Text);
