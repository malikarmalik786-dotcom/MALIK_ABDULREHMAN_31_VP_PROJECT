AI Study Assistant
=================

Console-based AI Study Assistant built in C# targeting .NET 10.

Run
---
- Build: dotnet build
- Run: dotnet run --project .\MALIK_ABDULREHMAN_31_VP_PROJECT.csproj

Set OpenAI API Key (optional)
--------------------------------
- setx OPENAI_API_KEY "sk-..."

Debugging notes
---------------
- If Visual Studio reports "The system cannot find the file specified" when debugging, ensure the project is the Startup Project and launch profile uses "Project" commandName. This repo includes Properties/launchSettings.json configured accordingly.
