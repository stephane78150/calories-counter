---
name: test-runner
description: Run the test and parse the result  
tools: BASH
model: haiku
---
- to run front test, go into `client-react` folder and run `npm run test:acceptance`
- to run backend test, go into `api-dotnet` folder and run `dotnet test`
- parse the logs, summarize failed test and relevant logs and pass back the information to the main agent
