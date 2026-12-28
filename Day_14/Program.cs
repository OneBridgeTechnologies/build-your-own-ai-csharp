using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var rules = "Answer only from this text, in one short sentence. " +
    "If the answer is not there, say you don't know.\n" + File.ReadAllText("policy.txt");
var tests = File.ReadAllLines("tests.txt");
var passed = 0;

foreach (var test in tests)
{
    var part = test.Split('|');
    var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
        options = new { temperature = 0 }, messages = new[] {
            new { role = "system", content = rules },
            new { role = "user", content = part[0] } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());

    var ok = $"{json!["message"]!["content"]}".Contains(part[1]);
    if (ok) passed++;
    Console.WriteLine((ok ? "PASS  " : "FAIL  ") + part[0]);
}
Console.WriteLine($"{passed} of {tests.Length} passed");
