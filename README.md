# Build Your Own AI in C#

The code for the 30-day video course by [One Bridge Technologies](https://onebridgetechnologies.com.au).

You start with an empty folder. After 30 short lessons you have your own AI assistant on a website. The AI runs on your own computer, so there is no monthly fee and no API key.

## What you need

- Windows 10 (22H2 or newer) or Windows 11
- 8 GB of RAM or more, and about 15 GB of free space
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [VS Code](https://code.visualstudio.com)
- [Ollama](https://ollama.com/download)

Then download the AI model:

```
ollama pull llama3.2
```

Some lessons need one more model:

| Lessons | Command |
|---|---|
| Day 13 | `ollama pull llama3.2:1b` |
| Days 15 to 18 | `ollama pull nomic-embed-text` |

## How to run a lesson

1. On this page, click **Code**, then **Download ZIP**, and unzip it.
2. Open Command Prompt in the folder of the day, for example `Day_03`.
3. Type `dotnet run`.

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
