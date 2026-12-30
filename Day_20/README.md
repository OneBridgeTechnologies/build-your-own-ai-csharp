# Day 20: Look up an order for a customer

The AI finds the order number in the message, and your code looks for it in a file.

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

Type this:

```
Where is order 1042?
```

## What you should see

The coffee beans are on the way, and arrive on Friday. Run it again with order 9999, and it should say that it cannot find the order.

AI writes its answers new each time, so your words can be different.

## Now change it

Add your own orders to `orders.csv`.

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

[Day 19](../Day_19) | [All lessons](../README.md) | [Day 21: An assistant that does several steps](../Day_21)

Need help? <info@onebridgetechnologies.com.au>
