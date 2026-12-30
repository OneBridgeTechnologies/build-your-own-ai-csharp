# Day 4: Give your bot a job

A few rules in plain English turn a general chatbot into a helper for one business.

## Before you start

Go back to the main folder and double-click `INSTALL.bat`. You do this only once, for the whole course.

## Run it the easy way

1. Open this folder on your PC.
2. Double-click `RUN.bat`.
3. Wait a few seconds. The first answer takes longer, because the AI model has to load.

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

To stop the program, press Ctrl + C in the black window. If it asks *Terminate batch job (Y/N)?*, type Y and press Enter.

## Try this

Type these lines, one at a time:

```
Can I book a table?
Who won the football?
```

## What you should see

It asks for your name and the time. Then it stays with the cafe, and does not talk about football.

AI writes its answers new each time, so your words can be different.

## Now change it

Open `Program.cs` and change the rules for your own business.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `MyChatbot.csproj` | the project file |
| `RUN.bat` | starts the lesson with a double-click |

## If something goes wrong

| Problem | What to do |
|---|---|
| Windows protected your PC | This can appear for files from the internet. Right-click `RUN.bat` and choose **Edit** to read it. If you are happy with it, click **More info**, then **Run anyway**. |
| `dotnet` is not recognized | Run `INSTALL.bat`, then open a new black window. |
| Connection refused | Open **Ollama** from the Start menu, and try again. |
| It is very slow | Close other programs. The first answer is always the slowest. |

---

[Day 3](../Day_03) | [All lessons](../README.md) | [Day 5: Answers that appear live](../Day_05)

Need help? <info@onebridgetechnologies.com.au>
