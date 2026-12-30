# Day 17: Chat with many documents

The program finds the best lines in many files, and the AI answers from them.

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
   ollama pull nomic-embed-text
   ```

4. Start the program.

   ```
   dotnet run
   ```

To stop the program, press Ctrl + C in the black window. If it asks *Terminate batch job (Y/N)?*, type Y and press Enter.

## Try this

Type these lines, one at a time:

```
Can I bring my puppy?
Are you open on Sunday?
```

## What you should see

Dogs are welcome at the outdoor tables. And the cafe is closed on Sunday.

AI writes its answers new each time, so your words can be different.

## Now change it

Add your own text files to the `docs` folder. Write one clear fact on each line.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `docs` | a folder with the text files |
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

[Day 16](../Day_16) | [All lessons](../README.md) | [Day 18: Show where the answer came from](../Day_18)

Need help? <info@onebridgetechnologies.com.au>
