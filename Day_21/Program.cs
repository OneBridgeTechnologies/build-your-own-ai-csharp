using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var tools = JsonNode.Parse(File.ReadAllText("tools.json"));
var messages = new JsonArray(new JsonObject { ["role"] = "system", ["content"] =
    "You help customers with their orders. Use the tools. " +
    "Then tell the customer the result, in one short sentence." });
Console.Write("You: ");
messages.Add(new JsonObject { ["role"] = "user", ["content"] = Console.ReadLine() });

foreach (var round in Enumerable.Range(1, 5))
{
    var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", messages, tools,
        stream = false, options = new { temperature = 0 } });
    var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
    var message = json!["message"]!.DeepClone();
    messages.Add(message);
    if (message["tool_calls"] is not JsonArray calls)
    {
        Console.WriteLine($"Bot: {message["content"]}");
        return;
    }

    foreach (var call in calls)
    {
        var name = $"{call!["function"]!["name"]}";
        var data = call["function"]!["arguments"]!;
        Console.WriteLine($"Tool: {name} {data["number"]} {data["day"]}");

        var result = "Order not found";
        if (name == "find_order")
            foreach (var line in File.ReadAllLines("orders.csv"))
                if (line.StartsWith(data["number"] + ",")) result = line;
        if (name == "change_day")
        {
            Console.Write("Allow this change? (y/n) ");
            if (Console.ReadLine() == "y")
            {
                File.AppendAllText("changes.txt", $"{data["number"]}: {data["day"]}\n");
                Console.WriteLine($"Done! Order {data["number"]} will now arrive on {data["day"]}.");
            }
            else Console.WriteLine("No change. The day stays the same.");
            return;
        }
        Console.WriteLine($"      {result}");
        messages.Add(new JsonObject {
            ["role"] = "tool", ["tool_name"] = name, ["content"] = result });
    }
}
