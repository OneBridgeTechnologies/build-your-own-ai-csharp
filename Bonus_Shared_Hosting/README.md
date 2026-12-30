# Bonus: use shared hosting

Shared hosting can't run Ollama. In this version the AI runs on Ollama's online service, and your website stays on your hosting.

## Get ready

1. Make an account at [ollama.com](https://ollama.com), then create a key at <https://ollama.com/settings/keys>.
2. Check the prices at <https://ollama.com/pricing>, and add a small credit to your account. In our test, a new account with no credit got no answer (error 402). You can leave auto-reload off.
3. In this folder, make a copy of `key.example.json`, and call the copy `key.json`.
4. Open `key.json` and paste your key inside.

`key.json` is like a password. Never share it. This project's `.gitignore` keeps it out of GitHub.

## Try it on your PC

Double-click `RUN.bat`. The first time, it makes `key.json` and opens it, so you can paste your key.

Or type:

```
dotnet run
```

Then open <http://localhost:5000>.

## Put it on your hosting

Your hosting must support ASP.NET Core (.NET 10), let your website call other websites, and let it save files.

```
dotnet publish -c Release -o site
```

Upload everything inside the `site` folder. Check that `key.json` and `policy.txt` are there too.

## Where does the answer come from?

The facts come from your own `policy.txt`. Your C# code sends them to the online AI with every question, and the AI writes the answer. If the answer is not in the file, the bot says: Sorry, I don't know.

## If you see "Sorry, I can't answer right now"

Look for a number in the black window.

| Number | What to do |
|---|---|
| 401 | Check the key in `key.json` |
| 402 | Add credit to your Ollama account |
| 404 | Check the name of the model in `Program.cs` |
| 429 | Wait a moment, then try again |

## Good to know

- The code allows 500 messages a day for all visitors together. Change `PermitLimit` in `Program.cs` to change it. The count starts again when the website restarts, so watch your usage on ollama.com too.
- To use another model, change `gemma4:31b` to a name from Ollama's [cloud models](https://ollama.com/search?c=cloud).
- Visitors' messages go to an online service. Say this in your privacy policy.
- Names and emails are saved in `enquiries.csv`. Keep that file private.
