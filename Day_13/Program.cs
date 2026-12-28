using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var models = new[] { "llama3.2:1b", "llama3.2" };
Console.Write("Question: ");
var question = Console.ReadLine();

foreach (var model in models)
{
    // load the model first, so the race is fair
    await ai.PostAsJsonAsync("/api/chat", new { model, messages = new object[0] });

    var clock = System.Diagnostics.Stopwatch.StartNew();
    var res = await ai.PostAsJsonAsync("/api/chat", new { model, stream = false,
        messages = new[] { new { role = "user", content = question } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    Console.WriteLine($"\n{model}: {clock.Elapsed.TotalSeconds:0.0} seconds");
    Console.WriteLine(json!["message"]!["content"]);
}
