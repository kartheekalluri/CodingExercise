# AI-assisted development

## Tools and workflow

I used ChatGPT for requirements analysis, architecture discussions and prompt preparation. I used Codex in VS Code for implementation, testing and documentation. I set the scope and architecture, reviewed progress between milestones and kept commits under my control.

## Prompts that helped

These excerpts show how I directed the work.

**Confirm scope before coding**

> Summarize the functional requirements, technical expectations and acceptance criteria without adding or omitting requirements.

This separated the required features from examples in the PDF, such as the choice of UI interaction.

**Keep the implementation focused**

> No date input controls, search functionality, separate caching mechanism or unnecessary dependencies.

This kept dates.txt as the only input and made the saved JSON files serve both storage and reuse.

**Make each milestone reviewable**

> Start with the first incomplete milestone. Build, validate, update DEV_LOG.md and report results concisely. Stop for my review before continuing. Do not commit or push.

The review pauses gave me a chance to question choices such as sealing OpenMeteoClient. I kept that design after reviewing how the HTTP handler could be replaced in tests.

## Independent decisions and code authorship

**Project structure.** The initial AI recommendation was a single web project. I chose two independently runnable projects so I could start and test the controller-based API separately and verify the browser’s HTTP requests across local ports. The Razor Pages UI uses Bootstrap and vanilla JavaScript.

**Observability.** I chose structured console logging with .NET’s built-in `ILogger<T>` to trace each date through validation, retrieval and storage without adding dependencies. I wanted to compare request and reuse messages to troubleshoot failures and verify that refreshing the page avoided unnecessary Open-Meteo calls.

**UI behavior.** I chose client-side sorting on the Date heading to avoid another request and separate reporting for invalid dates so valid results remain visible.

Codex generated the application code. My independent contributions were the design decisions, constraints and milestone reviews.
