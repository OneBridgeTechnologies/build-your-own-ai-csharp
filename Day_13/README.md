# Day 13: Choose the right AI model

A small and a bigger model answer the same question, and you compare them.

## Before you start

Go back to the main folder and double-click `INSTALL.bat`. You do this only once, for the whole course.

## Run it the easy way

1. Open this folder on your PC.
2. Double-click `RUN.bat`.
3. Wait a few seconds. The first answer takes longer, because the AI model has to load.

## Or type the commands yourself

1. Open this folder on your PC.
2. Click the address bar at the top of the window, type `cmd`, and press Enter.
3. Download the AI models. If you already have them, this takes only a moment.

   ```
   ollama pull llama3.2
   ollama pull llama3.2:1b
   ```

4. Start the program.

   ```
   dotnet run
   ```

To stop the program, press Ctrl + C in the black window. If it asks *Terminate batch job (Y/N)?*, type Y and press Enter.

## Try this

Type this:

```
Why is the sky blue?
```

## What you should see

Two answers, and the time for each one. The times depend on your PC.

AI writes its answers new each time, so your words can be different.

## Now change it

Ask a real question from your own work, and choose the model that is good enough.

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

[Day 12](../Day_12) | [All lessons](../README.md) | [Day 14: Test your bot before customers do](../Day_14)

Need help? <info@onebridgetechnologies.com.au>
