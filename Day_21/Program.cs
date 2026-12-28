using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var tools = JsonNode.Parse(File.ReadAllText("tools.json"));
var messages = new JsonArray();
Console.Write("You: ");
messages.Add(new JsonObject { ["role"] = "user", ["content"] = Console.ReadLine() });

foreach (var step in Enumerable.Range(1, 5))
{
    var res = await ai.PostAsJsonAsync("/api/chat",
        new { model = "llama3.2", messages, tools, stream = false });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    var message = json!["message"]!.DeepClone();
    messages.Add(message);
    if (message["tool_calls"] is not JsonArray calls)
    {
        Console.WriteLine($"Bot: {message["content"]}");
        break;
    }

    foreach (var call in calls)
    {
        var name = $"{call!["function"]!["name"]}";
        var data = call["function"]!["arguments"]!;
        Console.WriteLine($"Step {step}: {name} {data["number"]} {data["day"]}");

        var result = "Not found";
        if (name == "find_order")
            foreach (var line in File.ReadAllLines("orders.csv"))
                if (line.StartsWith(data["number"] + ",")) result = line;
        if (name == "change_day")
        {
            Console.Write("Allow this change? (y/n) ");
            result = Console.ReadLine() == "y" ? "Changed" : "The owner said no";
            if (result == "Changed")
                File.AppendAllText("changes.txt", $"{data["number"]}: {data["day"]}\n");
        }
        messages.Add(new JsonObject {
            ["role"] = "tool", ["tool_name"] = name, ["content"] = result });
    }
}
