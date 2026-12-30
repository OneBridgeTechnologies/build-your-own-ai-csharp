using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var chunks = new string[0];
foreach (var file in Directory.GetFiles("docs"))
    foreach (var line in File.ReadAllLines(file))
        chunks = [.. chunks, $"{Path.GetFileName(file)}: {line}"];

var input = new JsonArray();
foreach (var chunk in chunks) input.Add("search_document: " + chunk);
var res = await ai.PostAsJsonAsync("/api/embed", new { model = "nomic-embed-text", input });
var docs = JsonNode.Parse(await res.Content.ReadAsStringAsync())!["embeddings"]!;

while (true)
{
    Console.Write("You: ");
    var question = Console.ReadLine() ?? "";
    res = await ai.PostAsJsonAsync("/api/embed",
        new { model = "nomic-embed-text", input = "search_query: " + question });
    var ask = JsonNode.Parse(await res.Content.ReadAsStringAsync())!["embeddings"]![0]!;

    var scores = new double[chunks.Length];
    foreach (var c in Enumerable.Range(0, chunks.Length))
        foreach (var i in Enumerable.Range(0, ask.AsArray().Count))
            scores[c] += (double)ask[i]! * (double)docs[c]![i]!;

    var ranked = (string[])chunks.Clone();
    Array.Sort(scores, ranked);
    Array.Reverse(ranked);
    var text = string.Join("\n", ranked.Take(3));

    res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
        options = new { temperature = 0 }, messages = new[] {
            new { role = "system", content = "You are the assistant for Sunny Cafe. " +
                "Answer in one short sentence, with these facts:\n" + text +
                "\nIf the facts don't answer the question, say you don't know." },
            new { role = "user", content = question } } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    Console.WriteLine($"Bot: {json!["message"]!["content"]}");
    Console.WriteLine($"Read from {ranked[0]}");
}
