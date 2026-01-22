# Setup Guide

Prerequisites
- .NET 9 SDK installed
- Playwright dependencies restored for the test project
- Local KNMR Webshop available at `http://localhost:5253/webshop.html`

Install Playwright Browsers
```
dotnet tool restore
npx playwright install
```

Run Only GPT‑5 Tests
```
dotnet test --filter "Model=GPT-5" --logger "console;verbosity=detailed"
```

Screenshots Folder
- Created at `WebShopTests.BlackBox/GPT_5_PromptA/screenshots`
- Ensure write permissions; tests save evidence here

Troubleshooting
- If tests time out, verify the local site is running
- Increase default timeout by editing `SetDefaultTimeout(30000)` in test classes
- Use verbose logs with `--logger "console;verbosity=detailed"`
