using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var words = new[] { "dog", "puppy", "car" };

var res = await ai.PostAsJsonAsync("/api/embed", new { model = "nomic-embed-text", input = words });
var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
var lists = json!["embeddings"]!;
var size = lists[0]!.AsArray().Count;
Console.WriteLine($"Each word is now a list of {size} numbers");

foreach (var other in new[] { 1, 2 })
{
    var score = 0.0;
    foreach (var i in Enumerable.Range(0, size))
        score += (double)lists[0]![i]! * (double)lists[other]![i]!;

    Console.WriteLine($"{words[0]} and {words[other]}: {score:0.00}");
}
