using System.Collections.Concurrent;
using Microsoft.AspNetCore.HttpOverrides;
using System.Threading.RateLimiting;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("chat", web => RateLimitPartition.GetFixedWindowLimiter(
        $"{web.Connection.RemoteIpAddress}",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});
builder.Configuration.AddJsonFile("key.json");
var app = builder.Build();

var ai = new HttpClient { BaseAddress = new("https://ollama.com"),
    Timeout = TimeSpan.FromMinutes(1) };
ai.DefaultRequestHeaders.Authorization = new("Bearer", app.Configuration["Key"]);

// this AI service costs money, so set a limit for the whole day
var today = new FixedWindowRateLimiter(new()
    { PermitLimit = 500, Window = TimeSpan.FromDays(1) });

var chats = new ConcurrentDictionary<string, JsonArray>();
var rules = "You are the friendly assistant for Sunny Cafe. " +
    "Answer in one short sentence, and only with these facts:\n" +
    File.ReadAllText("policy.txt") +
    "If the facts don't answer the question, say: Sorry, I don't know. Please leave a message.";

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRateLimiter();

app.MapPost("/chat", async (Question question, HttpContext web) =>
{
    if (string.IsNullOrWhiteSpace(question.Text) || question.Text.Length > 500)
        return Results.BadRequest(new { answer = "Please write a short question." });

    if (!today.AttemptAcquire().IsAcquired)
        return Results.Ok(new { answer = "I am very busy today. Please leave a message." });

    var id = web.Request.Cookies["visitor"] ?? Guid.NewGuid().ToString();
    web.Response.Cookies.Append("visitor", id, new CookieOptions
        { HttpOnly = true, Secure = web.Request.IsHttps });

    var history = chats.GetOrAdd(id, _ => new JsonArray(
        new JsonObject { ["role"] = "system", ["content"] = $"Today is {DateTime.Now.DayOfWeek}. {rules}" }));
    history.Add(new JsonObject { ["role"] = "user", ["content"] = question.Text });

    try
    {
        var res = await ai.PostAsJsonAsync("/api/chat",
            new { model = "gemma4:31b", messages = history, stream = false });
        res.EnsureSuccessStatusCode();
        var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
        history.Add(json!["message"]!.DeepClone());
        while (history.Count > 21) history.RemoveAt(1);
        return Results.Ok(new { answer = $"{json!["message"]!["content"]}" });
    }
    catch (Exception error)
    {
        app.Logger.LogError(error, "The chat failed");
        history.RemoveAt(history.Count - 1);
        return Results.Ok(new { answer = "Sorry, I can't answer right now. Please try again soon." });
    }
}).RequireRateLimiting("chat");

app.MapPost("/enquiry", (Enquiry enquiry) =>
{
    if (enquiry is not { Name.Length: > 0 and < 100, Email.Length: < 200, Message.Length: < 1000 }
        || !enquiry.Email.Contains('@'))
        return Results.BadRequest(new { answer = "Please check your name and email." });

    var line = string.Join(",", Safe(enquiry.Name), Safe(enquiry.Email), Safe(enquiry.Message));
    File.AppendAllText("enquiries.csv", $"{DateTime.Now:yyyy-MM-dd HH:mm},{line}\n");
    return Results.Ok(new { answer = "Thank you! We will write to you soon." });
}).RequireRateLimiting("chat");

// keep the file safe to open in Excel
static string Safe(string value)
{
    value = value.Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ").Trim();
    var risky = "=+-@".Contains(value.FirstOrDefault('x'));
    return $"\"{(risky ? "'" : "")}{value}\"";
}

app.Run();

record Question(string Text);
record Enquiry(string Name, string Email, string Message);
