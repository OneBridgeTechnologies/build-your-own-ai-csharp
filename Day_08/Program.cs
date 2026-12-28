using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var report = File.ReadAllText("report.txt");
var rules = "Summarise this document in 3 short lines. Use simple words. " +
    "Keep the important names, numbers and dates. Do not add anything new.";

var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
    options = new { num_ctx = 8192, temperature = 0 },
    messages = new[] {
        new { role = "system", content = rules },
        new { role = "user", content = report } } });

var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
Console.WriteLine(json!["message"]!["content"]);
