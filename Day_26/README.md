# Day 26: Add your brand, on every screen

Your logo, your colours, and a page that works on a phone.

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
Can I bring my dog?
```

## What you should see

The same chat with the new look. Make the browser window narrow, and everything moves into one column.

AI writes its answers new each time, so your words can be different.

## Now change it

Change the colours at the top of `wwwroot/style.css`, and put your own logo in `wwwroot/logo.svg`.

## The files

| File | What it is |
|---|---|
| `Program.cs` | the code of this lesson |
| `wwwroot` | the files for the web page |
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

[Day 25](../Day_25) | [All lessons](../README.md) | [Day 27: Keep it safe](../Day_27)

Need help? <info@onebridgetechnologies.com.au>
