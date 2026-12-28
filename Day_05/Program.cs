using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var history = new JsonArray();

while (true)
{
    Console.Write("You: ");
    history.Add(new JsonObject { ["role"] = "user", ["content"] = Console.ReadLine() });

    var ask = new HttpRequestMessage(HttpMethod.Post, "/api/chat") { Content =
        JsonContent.Create(new { model = "llama3.2", messages = history, stream = true }) };
    var res = await ai.SendAsync(ask, HttpCompletionOption.ResponseHeadersRead);
    var reader = new StreamReader(await res.Content.ReadAsStreamAsync());

    var answer = "";
    Console.Write("Bot: ");
    while (await reader.ReadLineAsync() is string line)
    {
        var word = $"{JsonNode.Parse(line)!["message"]!["content"]}";
        Console.Write(word);
        answer += word;
    }
    Console.WriteLine();
    history.Add(new JsonObject { ["role"] = "assistant", ["content"] = answer });
}
