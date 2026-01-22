# Test Coverage Summary (GPT‑5)

Categories
- Authentication: 7 scenarios (modal open/close, register/login valid/invalid, duplicates)
- E‑Commerce: 6 scenarios (search, restore, no results, auth required, cart updates, product consistency)
- UI/UX: 12 scenarios (visibility, responsiveness desktop/tablet/mobile, back/refresh, hover, colors, loading, placeholder, footer)
- Validation: 10 scenarios (missing fields, short/special usernames, long/special queries, rapid clicks, SQLi, XSS, preserved state)
- Performance: 8 scenarios (page load, search latency, modal open, cart update, multiple searches, render time, registration time, under load)

Usability Heuristics
- Effectiveness, Efficiency, Error Tolerance, Consistency, Satisfaction

Metrics Captured
- Timings: DOM load, network idle, search latency, modal open, cart update
- Counts: product card visibility, cart counters
- Visuals: screenshots for key steps in each scenario

Filtering
- All tests tagged with `Trait("Model", TestCategories.GPT5)` to enable `--filter "Model=GPT-5"`.

Artifacts
- Screenshots saved under `GPT_5_PromptA/screenshots/`.
