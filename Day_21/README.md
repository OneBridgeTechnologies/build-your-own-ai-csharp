# Day 21: An assistant that does several steps

The AI uses tools step by step, and asks for your permission before it changes something.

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
Please find order 1042, and change the day to Saturday.
y
```

## What you should see

The tools on the screen, and the question: Allow this change? If you type y, the change is saved in `changes.txt`, and the program says that it is done. If you type n, nothing changes.

AI writes its answers new each time, so your words can be different.

## Now change it

Run it again, and type n.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `orders.csv` | the orders |
| `tools.json` | the tools that the AI may use |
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

[Day 20](../Day_20) | [All lessons](../README.md) | [Day 22: Your first web page in C#](../Day_22)

Need help? <info@onebridgetechnologies.com.au>
