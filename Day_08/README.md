# Day 8: Summarise any document

AI turns one page into a short summary.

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

## What you should see

A short summary with the sales, the coffee machine and the new workers. Always check the numbers in the report.

AI writes its answers new each time, so your words can be different.

## Now change it

Put your own text in `report.txt`, or change the rules in `Program.cs`.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `report.txt` | the text to summarise |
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

[Day 7](../Day_07) | [All lessons](../README.md) | [Day 9: Write replies to customers](../Day_09)

Need help? <info@onebridgetechnologies.com.au>
