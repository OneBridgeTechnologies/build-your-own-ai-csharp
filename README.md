# Build Your Own AI in C#

The code for the 30-day video course by [One Bridge Technologies](https://onebridgetechnologies.com.au).

You start with an empty folder. After 30 short lessons you have your own AI assistant on a website. The AI runs on your own computer, so there is no monthly fee and no API key.

## Start here

1. On this page, click the green **Code** button, then **Download ZIP**.
2. Right-click the ZIP file and choose **Extract All**. Please don't run the files inside the ZIP.
3. Open the new folder and double-click **`INSTALL.bat`**. It installs what is missing, and skips what you already have.
4. When you see **FINISHED**, open the folder **`Day_01`** and double-click **`RUN.bat`**.

Every lesson has its own guide with every step. Click a lesson below to read it.

**Windows protected your PC?** Windows can show this for files from the internet. Right-click the file and choose **Edit** to read what it does. If you are happy with it, click **More info**, then **Run anyway**.

## What you need

- Windows 10 (22H2 or newer) or Windows 11
- 8 GB of RAM or more, and about 15 GB of free space
- Internet for the installation

`INSTALL.bat` installs these for you. You can also install them yourself:

| Program | What it does |
|---|---|
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | runs the code |
| [VS Code](https://code.visualstudio.com) | to read and change the code |
| [Ollama](https://ollama.com/download) | runs the AI on your PC |

Then download the AI models:

| Model | Lessons | Command |
|---|---|---|
| `llama3.2` | most lessons | `ollama pull llama3.2` |
| `llama3.2:1b` | Day 13 | `ollama pull llama3.2:1b` |
| `nomic-embed-text` | Days 15 to 18 | `ollama pull nomic-embed-text` |

## The batch files: what they do and how to use them

A batch file (`.bat`) is a small text file with commands for Windows. You double-click it, and it types the commands for you. To read one before you use it, right-click it and choose **Edit**.

### INSTALL.bat

Use it **once**, before your first lesson.

1. Double-click `INSTALL.bat` in the main folder.
2. Read the short text, then press any key to start.
3. If it asks you to agree to terms, read them, then type Y and press Enter. If Windows asks for permission to install a program, check the name, then click **Yes**.
4. Wait for **FINISHED**. The downloads are large, so this can take a while.

What it does, step by step:

| Step | What happens |
|---|---|
| 1 of 4 | Looks for the .NET 10 SDK, and installs it if it is missing |
| 2 of 4 | Looks for VS Code, and installs it if it is missing |
| 3 of 4 | Looks for Ollama, installs it if it is missing, and starts it |
| 4 of 4 | Downloads the three AI models that you don't have yet |

It uses **winget**, the installer tool from Microsoft. If something stops, start it again. It skips the parts that are ready.

### RUN.bat

Use it **every time** you want to run a lesson. Each lesson folder has its own.

1. Open the folder of the lesson, for example `Day_02`.
2. Double-click `RUN.bat`.
3. The window shows what to type. For Days 22 to 30, your browser opens the page.
4. To stop, press Ctrl + C. If it asks *Terminate batch job (Y/N)?*, type Y and press Enter.

What it does, step by step:

1. Checks that .NET is installed.
2. Starts Ollama, if it is not running.
3. Downloads the AI model of the lesson, if it is missing.
4. Starts the program with `dotnet run`.

### Remove everything

Open Windows **Settings**, then **Apps**, then **Installed apps**. There you can uninstall Ollama, VS Code and .NET. To free the space of a model, type `ollama rm llama3.2` before you uninstall Ollama.

## Run a lesson without the batch file

1. Open the folder of the lesson, for example `Day_03`.
2. Click the address bar at the top of the window, type `cmd`, and press Enter.
3. Type `dotnet run` and press Enter.

For Days 22 to 30, open <http://localhost:5000> in your browser after you start the program. Press Ctrl + C to stop it.

## The lessons

**Week 1: Your first chatbot**

| Day | Lesson |
|---|---|
| [1](Day_01) | Run AI on your own PC |
| [2](Day_02) | The chatbot that remembers |
| [3](Day_03) | Teach the bot your own files |
| [4](Day_04) | Give your bot a job |
| [5](Day_05) | Answers that appear live |
| [6](Day_06) | Save the conversation |
| [7](Day_07) | Turn messages into data |

**Week 2: Useful tools for a small business**

| Day | Lesson |
|---|---|
| [8](Day_08) | Summarise any document |
| [9](Day_09) | Write replies to customers |
| [10](Day_10) | Sort messages automatically |
| [11](Day_11) | Read an invoice into a table |
| [12](Day_12) | Translate for your customers |
| [13](Day_13) | Choose the right AI model |
| [14](Day_14) | Test your bot before customers do |

**Week 3: Smarter search and actions**

| Day | Lesson |
|---|---|
| [15](Day_15) | How a computer understands meaning |
| [16](Day_16) | Search by meaning |
| [17](Day_17) | Chat with many documents |
| [18](Day_18) | Show where the answer came from |
| [19](Day_19) | Let AI use your code |
| [20](Day_20) | Look up an order for a customer |
| [21](Day_21) | An assistant that does several steps |

**Week 4: Put it on a website**

| Day | Lesson |
|---|---|
| [22](Day_22) | Your first web page in C# |
| [23](Day_23) | Connect the page to your AI |
| [24](Day_24) | Build the chat window |
| [25](Day_25) | A separate chat for every visitor |
| [26](Day_26) | Add your brand, on every screen |
| [27](Day_27) | Keep it safe |
| [28](Day_28) | Collect customer enquiries |
| [29](Day_29) | Put it online |
| [30](Day_30) | Your complete AI assistant |

**Bonus**

| Video | Lesson |
|---|---|
| [Bonus](Bonus_Shared_Hosting) | No server? Use shared hosting |

## If something goes wrong

| Problem | What to do |
|---|---|
| `dotnet` is not recognized | Close Command Prompt and open it again. |
| Connection refused | Open Ollama from the Start menu. |
| It feels slow | Run `ollama pull llama3.2:1b`, then change `llama3.2` to `llama3.2:1b` in the code. |

## Good to know

- To publish Day 30, `policy.txt` must be inside the `site` folder. The project file here does this for you.
- AI can make mistakes. Always check important answers.
- Never open Ollama (port 11434) to the internet. It has no password.
- Day 28 saves names and emails in `enquiries.csv`. Keep that file private.
- Sunny Cafe and all the people in the examples are invented.

## Support

Website: <https://onebridgetechnologies.com.au>
Email: <info@onebridgetechnologies.com.au>
