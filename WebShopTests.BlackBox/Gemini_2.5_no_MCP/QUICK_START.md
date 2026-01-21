# Quick Start Guide

This guide provides the essential steps to get the test environment set up and running.

## Prerequisites

1.  **.NET SDK:** Ensure you have the .NET 9.0 SDK or later installed. You can download it from the [official .NET website](https://dotnet.microsoft.com/download).
2.  **IDE:** A code editor like Visual Studio or VS Code.

## Setup Instructions

### 1. Restore Dependencies

Navigate to the root directory of the `Webshop_Blackbox_Tests` solution in your terminal and run the following command to restore the necessary NuGet packages:

```bash
dotnet restore
```

### 2. Install Playwright Browsers

Playwright requires a one-time installation of the browsers it uses for automation (Chromium, Firefox, WebKit). The test setup will attempt to do this automatically, but you can also run it manually from the `WebShopTests.BlackBox` project directory:

```bash
dotnet run --project WebShopTests.BlackBox -- install
```
or simply:
```bash
playwright install
```

### 3. Build the Project

Compile the test project to ensure there are no build errors:

```bash
dotnet build
```

### 4. Run the Tests

You are now ready to execute the tests. Refer to the `TEST_EXECUTION_GUIDE.md` for detailed instructions on how to run the tests and view the results.
