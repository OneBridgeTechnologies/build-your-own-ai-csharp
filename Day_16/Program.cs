using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var facts = File.ReadAllLines("facts.txt");
Console.Write("Question: ");
var question = Console.ReadLine();

var input = new JsonArray($"search_query: {question}");
foreach (var fact in facts) input.Add($"search_document: {fact}");

var res = await ai.PostAsJsonAsync("/api/embed", new { model = "nomic-embed-text", input });
var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
var lists = json!["embeddings"]!;

var scores = new double[facts.Length];
foreach (var f in Enumerable.Range(0, facts.Length))
    foreach (var i in Enumerable.Range(0, lists[0]!.AsArray().Count))
        scores[f] += (double)lists[0]![i]! * (double)lists[f + 1]![i]!;

var best = Array.IndexOf(scores, scores.Max());
Console.WriteLine($"Best match: {facts[best]}");
