using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
Console.OutputEncoding = System.Text.Encoding.UTF8;
var languages = new[] { "Spanish", "French", "German" };

Console.Write("Your message: ");
var message = Console.ReadLine() ?? "";

foreach (var language in languages)
{
    var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
        options = new { temperature = 0 }, messages = new[] {
            new { role = "system", content = "Translate the message into " + language +
                ". Keep names and numbers the same. Reply with the translation only." },
            new { role = "user", content = message } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    Console.WriteLine($"{language}: {json!["message"]!["content"]}");
}
