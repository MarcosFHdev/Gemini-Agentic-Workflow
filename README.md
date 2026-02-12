# Gemini Agentic Translator

[![es](https://img.shields.io/badge/lang-es-yellow.svg)](https://github.com/MarcosFHdev/Gemini-Agentic-Workflow/blob/master/README.es.md)

![.NET](https://img.shields.io/badge/.NET-10.0-blue) ![C#](https://img.shields.io/badge/C%23-14.0-blue) ![Status](https://img.shields.io/badge/status-experimental-yellow)

A minimal, interactive console application that demonstrates an agentic workflow for translation using Google Gemini (Gemini 2.5 Flash). Multiple AI agents collaborate in sequence: a `TranslatorAgent` translates Spanish to a user-selected language, and a `QualityAgent` reviews the translation and only suggests improvements if it detects errors.

Key features:
- Sequential agentic workflow using `AgentWorkflowBuilder.BuildSequential`.
- Uses Gemini 2.5 Flash via `GeminiDotnet` and `Microsoft.Agents.AI`.
- Interactive, prompt-driven flow that asks for the target language and your Gemini API key.
- Full UTF-8 support for multilingual text including Japanese, emojis, and other Unicode characters.

## Requirements
- .NET SDK 10 or later installed.
- A Google Gemini API key (Gemini). The application requests the API key at runtime.

## Installation & Run
1. Clone or copy the repository to your machine.
2. Open a terminal and navigate to the project directory containing the `Program.cs` file.
3. Build the project:

```
dotnet build
```

4. Run the application:

```
dotnet run
```

When running, the program will:
- Prompt for the target language (e.g., Japanese, French, German, etc.).
- Ask you to confirm the language.
- Ask for your Gemini API key.
- Accept input text and produce a translation followed (if needed) by quality suggestions from the reviewer agent.

## Note about characters and fonts
The application uses UTF-8 encoding and supports a wide range of Unicode characters. To ensure proper display of characters such as Japanese, Chinese, or emojis in your console, use a font that includes those glyphs (for example: `MS Gothic`, `Cascadia Code`, or another Unicode-capable font) and ensure your terminal is set to UTF-8 encoding.

On Windows, you may need to select an appropriate font in the console properties or use Windows Terminal with a profile that uses a Unicode-capable font.

## Implementation details (brief)
- Model: Gemini 2.5 Flash.
- Workflow: Sequential; first translation, then quality review.
- Agents used: `TranslatorAgent` (performs translation) and `QualityAgent` (performs post-translation review).
- Libraries: `GeminiDotnet`, `Microsoft.Agents.AI`, `Microsoft.Extensions.AI`.

---
> "This readme is made with an agent; the rest of the code is not."
> "Este readme esta hecho con un agente el resto del codigo no"
