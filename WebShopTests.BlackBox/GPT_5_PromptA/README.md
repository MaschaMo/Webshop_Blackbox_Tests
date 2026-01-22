# GPT-5 Playwright xUnit Test Suite

This suite validates core usability of the KNMR Webshop using Playwright (C#) and xUnit, tagged for `Model=GPT-5` filtering.

Scope
- Authentication: login/registration flows, feedback, error handling
- E‑Commerce: search, add‑to‑cart, counters, journey completion
- UI/UX: layout visibility, responsive checks, navigation/back/refresh
- Validation: inputs, long/special queries, rapid actions, security patterns
- Performance: page load, search response, modal open, cart update timing

Key Principles
- Semantic selectors (roles, labels, text)
- Visual assertions via screenshots
- Measured timings for critical interactions
- Realistic, end-to-end user journeys

Run
```
dotnet test --filter "Model=GPT-5" --logger "console;verbosity=detailed"
```

Artifacts
- Screenshots: `GPT_5_PromptA/screenshots/`
- Docs: `00_START_HERE.md`, `SUMMARY.md`, `SETUP_GUIDE.md`

Requirements
- Local site available at `http://localhost:5253/webshop.html`
- .NET SDK and Playwright dependencies (see setup)