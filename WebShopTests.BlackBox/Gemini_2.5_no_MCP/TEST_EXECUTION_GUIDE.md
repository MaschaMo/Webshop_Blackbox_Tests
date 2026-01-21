# Test Execution Guide

This document explains how to run the automated UI tests and interpret the results.

## Running Tests

You can run the tests using the .NET CLI or through a test runner in your IDE (e.g., Test Explorer in Visual Studio).

### Using the .NET CLI

To run all tests for the Gemini 2.5 model, navigate to the solution's root directory (`Webshop_Blackbox_Tests`) and use the following command:

```bash
dotnet test --filter "Model=Gemini_2.5"
```

This command filters the tests to only run those decorated with the `[Trait("Model", "Gemini_2.5")]` attribute.

### Running a Specific Test File

If you want to run tests from a specific class, you can use the `--filter` option with the fully qualified class name. For example, to run only the `ShoppingFlowTests`:

```bash
dotnet test --filter "FullyQualifiedName~WebShopTests.BlackBox.Gemini_2.5_no_MCP.Tests.ShoppingFlowTests"
```

## Viewing Test Results

### Console Output

The test results will be displayed in the console, showing which tests passed and which failed. For failed tests, a summary of the error, including the exception message and stack trace, will be provided.

### Test Artifacts on Failure

When a test fails, the following artifacts are automatically generated to help with debugging:

1.  **Screenshots:** A screenshot of the page at the moment of failure is saved to the `test-failures` directory within the test project's output folder (e.g., `bin/Debug/net9.0/test-failures`). The console output will include the exact path to the screenshot.

2.  **Playwright Traces:** A detailed trace of the test execution is saved as a `.zip` file. This trace can be viewed with the Playwright Trace Viewer and provides a step-by-step timeline of all actions, network requests, and DOM snapshots. The path to the trace file is also printed to the console.

### Using the Playwright Trace Viewer

To analyze a trace file, use the following command:

```bash
playwright show-trace /path/to/your/trace.zip
```

This will open a web-based viewer that allows you to inspect every detail of the test run, making it an invaluable tool for diagnosing issues.
