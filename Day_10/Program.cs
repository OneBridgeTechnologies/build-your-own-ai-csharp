using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var labels = new[] { "sales", "support", "spam" };
var form = new { type = "object", required = new[] { "label" },
    properties = new { label = new { type = "string", @enum = labels } } };
var rules = "Choose one label. sales: wants to buy or book. " +
    "support: has a complaint or a problem. spam: adverts and tricks.";

foreach (var message in File.ReadAllLines("inbox.txt"))
{
    var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
        format = form, options = new { temperature = 0 }, messages = new[] {
            new { role = "system", content = rules },
            new { role = "user", content = message } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    var label = $"{JsonNode.Parse($"{json!["message"]!["content"]}")!["label"]}";

    Console.WriteLine($"{label.ToUpper(),-9}{message}");
    File.AppendAllText(label + ".txt", message + "\n");
}
