# CS.BOT – Cybersecurity Awareness Chatbot

CS.BOT is a Windows Forms desktop chatbot (C# / .NET 10) that teaches users about cybersecurity through conversation. It answers questions on common security topics, adapts to the user's tone, runs a quiz, and includes a task assistant with reminders stored in MySQL.

> Built by **Alex Olalere** as the PROG6221 portfolio project for the Bachelor of Computer and Information Sciences in Application Development (Emeris / The IIE), 2026. This is the final (Part 3) build, extending Parts 1 and 2.

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4) ![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4) ![MySQL](https://img.shields.io/badge/MySQL-Task%20storage-4479A1)

## Features

- **Cybersecurity topics:** guided Q&A on social engineering, malware and password security
- **Sentiment-aware replies:** detects the user's tone (for example curious, scared, angry or frustrated) and responds with empathy
- **Memory:** remembers the user's name and favourite topic during the session
- **Task assistant (MySQL):** add, view, complete and delete cybersecurity tasks with optional reminders; tasks persist between runs
- **Quiz:** multiple-choice and true/false questions with instant feedback, explanations and a final score
- **NLP command recognition:** the same request works in different wordings ("show my tasks", "view tasks", "list tasks")
- **Activity log:** records tasks added, reminders set, quizzes taken and questions answered
- **Voice greeting and ASCII logo** on startup

## Getting started

### Prerequisites
- Windows with the [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL Server running locally

### Configure the database connection
No database password is stored in this repository. Set it as an environment variable before running (PowerShell):

```powershell
$env:CSBOT_DB_PASSWORD = "<your MySQL password>"
# Optional overrides (defaults shown)
$env:CSBOT_DB_HOST = "127.0.0.1"
$env:CSBOT_DB_PORT = "3306"
$env:CSBOT_DB_USER = "root"
```

On first run the app creates the `cyberBotDb` database and `tasks` table automatically.

### Run
```powershell
dotnet run --project CSBot_Part2.csproj
```
Or open `CSBot_Part2.slnx` in Visual Studio and press F5.

## How to use

Enter your name when the app starts, then type in the chat box:

| What you want to do | What to type |
| --- | --- |
| Explore a topic | `1`, `2` or `3` |
| Ask a question | Type it normally, e.g. `how do I recognise a phishing attack` |
| Add a task | `add task - Review privacy settings` |
| Set a reminder | When prompted, e.g. `remind me in 3 days` |
| View tasks | `show tasks` |
| Complete a task | `complete task 1` |
| Delete a task | `delete task 1` |
| Play the quiz | `start quiz` (answer A, B, C or D) |
| View the activity log | `show activity log` or `what have you done for me?` |
| Exit | `quit` |

## Project structure

| File | Responsibility |
| --- | --- |
| `Program.cs` | Application entry point |
| `Form1.cs`, `Form1.Designer.cs` | Chat user interface |
| `BotLaucher.cs` | Routes each message to the right handler |
| `ResponseManager.cs` | Answers for the cybersecurity topics |
| `SentimentManager.cs` | Detects emotion and returns empathetic responses |
| `Memory.cs` | Remembers the user's name and favourite topic |
| `NLP-KeywordRecognition.cs` | Works out the user's intent from their wording |
| `TaskAssistant.cs`, `TaskAttribute.cs` | Task conversation logic, reminders and the task model |
| `DbManager.cs` | MySQL create, read, update and delete operations |
| `Quiz.cs` | Cybersecurity quiz mini-game |
| `ActivityLog.cs` | Records and displays the activity log |
| `ASCIILogo.cs`, `VoicePlayer.cs` | Startup logo and spoken greeting |

## References

- Stack Overflow, rahul (CC BY-SA 2.5): https://stackoverflow.com/a/1345523
- Stack Overflow, nsx1luke (CC BY-SA 4.0): https://stackoverflow.com/a/62132487
- Rafael Oliveira, "NLP in C# made easy with spaCy & Catalyst": https://theolivenbaum.medium.com/nlp-in-c-made-easy-with-spacy-catalyst-acc93e005f3d
- Microsoft, "Choose a natural language processing technology": https://learn.microsoft.com/azure/architecture/data-guide/technology-choices/natural-language-processing

## Contact

**Alex Olalere** · [LinkedIn](https://www.linkedin.com/in/alex-olalere-626974360) · olalerealex92@gmail.com
