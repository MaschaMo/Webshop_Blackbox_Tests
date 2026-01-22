# KNMR Webshop Blackbox Tests – GPT-5 Prompt A

Welcome. This folder contains the GPT-5 targeted Playwright xUnit test suite.

What’s inside:
- Authentication, E‑Commerce, UI/UX, Validation, Performance test classes
- Screenshots captured during runs in `screenshots/`
- Guidance docs: `README.md`, `SUMMARY.md`, `SETUP_GUIDE.md`

Quick run (filters only GPT‑5 tests):
```
dotnet test --filter "Model=GPT-5" --logger "console;verbosity=detailed"
```

Target URL under test: http://localhost:5253/webshop.html

Tip: Ensure the local site is running before executing tests.
