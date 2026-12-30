# Day 29: Put it online

The website is ready for a real server.

## Before you start

Go back to the main folder and double-click `INSTALL.bat`. You do this only once, for the whole course.

## Run it the easy way

1. Open this folder on your PC.
2. Double-click `RUN.bat`.
3. Your browser opens <http://localhost:5000>. If the page is not there yet, wait a moment and refresh it.

## Or type the commands yourself

1. Open this folder on your PC.
2. Click the address bar at the top of the window, type `cmd`, and press Enter.
3. Download the AI model. If you already have it, this takes only a moment.

   ```
   ollama pull llama3.2
   ```

4. Start the program.

   ```
   dotnet run
   ```

5. Open <http://localhost:5000> in your browser.

To stop the program, press Ctrl + C in the black window. If it asks *Terminate batch job (Y/N)?*, type Y and press Enter.

## Try this

Type this:

```
What coffee do you recommend?
```

## What you should see

The website works on your PC as before.

AI writes its answers new each time, so your words can be different.

## Now change it

For a server, type `dotnet publish -c Release -o site`, copy the `site` folder to the server, and put your domain name in `Caddyfile`. Open only ports 80 and 443, and keep port 11434 closed.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `wwwroot` | the files for the web page |
| `Caddyfile` | the settings for https on a server |
| `MyWebsite.csproj` | the project file |
| `RUN.bat` | starts the lesson with a double-click |

## If something goes wrong

| Problem | What to do |
|---|---|
| Windows protected your PC | This can appear for files from the internet. Right-click `RUN.bat` and choose **Edit** to read it. If you are happy with it, click **More info**, then **Run anyway**. |
| `dotnet` is not recognized | Run `INSTALL.bat`, then open a new black window. |
| Connection refused | Open **Ollama** from the Start menu, and try again. |
| It is very slow | Close other programs. The first answer is always the slowest. |
| Address already in use | Another lesson is still running. Close its black window. |

---

[Day 28](../Day_28) | [All lessons](../README.md) | [Day 30: Your complete AI assistant](../Day_30)

Need help? <info@onebridgetechnologies.com.au>
