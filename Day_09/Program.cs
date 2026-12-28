using System.Net.Http.Json;
using System.Text.Json.Nodes;

var ai = new HttpClient { BaseAddress = new("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(5) };
var email = File.ReadAllText("email.txt");
Console.WriteLine(email);
Console.Write("Your notes: ");
var notes = Console.ReadLine();
var rules = "Write a short, polite reply to the customer. Use only the facts in the notes. " +
    "Do not promise anything else. Sign it: Sunny Cafe.";

var res = await ai.PostAsJsonAsync("/api/chat", new { model = "llama3.2", stream = false,
    messages = new[] {
        new { role = "system", content = rules },
        new { role = "user", content = "Email:\n" + email + "\nNotes:\n" + notes } } });
var json = JsonNode.Parse(await res.Content.ReadAsStringAsync());
var reply = $"{json!["message"]!["content"]}";

Console.WriteLine("\n" + reply);
Console.Write("\nSave this reply? (y/n) ");
if (Console.ReadLine() == "y") File.WriteAllText("reply.txt", reply);
