# Bonus: use shared hosting

Shared hosting can't run Ollama. In this version the AI runs on Ollama's online service, and your website stays on your hosting.

## Get ready

1. Make an account at [ollama.com](https://ollama.com), then create a key at <https://ollama.com/settings/keys>.
2. Check the prices at <https://ollama.com/pricing>. You may pay for each message.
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

## Good to know

- The code allows 500 messages a day for all visitors together. Change `PermitLimit` in `Program.cs` to change it. The count starts again when the website restarts, so watch your usage on ollama.com too.
- To use another model, change `gemma4:31b` to a name from Ollama's [cloud models](https://ollama.com/search?c=cloud).
- Visitors' messages go to an online service. Say this in your privacy policy.
- Names and emails are saved in `enquiries.csv`. Keep that file private.
