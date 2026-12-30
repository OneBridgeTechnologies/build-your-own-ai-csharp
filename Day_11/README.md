# Day 11: Read an invoice into a table

AI copies the items from an invoice, and your code checks the total.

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

Three items in a table, then: Total $180: correct

AI writes its answers new each time, so your words can be different.

## Now change it

Change the total in `invoice.txt` to 190, and run it again. The program should ask you to check the invoice.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `invoice.txt` | the invoice |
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

[Day 10](../Day_10) | [All lessons](../README.md) | [Day 12: Translate for your customers](../Day_12)

Need help? <info@onebridgetechnologies.com.au>
