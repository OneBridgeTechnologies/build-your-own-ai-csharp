# Day 2: The chatbot that remembers

The bot now keeps the whole conversation in a list, so it remembers what you said.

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
My name is Ali.
What is my name?
```

## What you should see

The bot remembers the name Ali.

AI writes its answers new each time, so your words can be different.

## Now change it

Use your own name, and ask about it a few messages later.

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

[Day 1](../Day_01) | [All lessons](../README.md) | [Day 3: Teach the bot your own files](../Day_03)

Need help? <info@onebridgetechnologies.com.au>
