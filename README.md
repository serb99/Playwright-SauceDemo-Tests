A complete end-to-end UI automation framework built on top of Playwright with C# and xUnit, following clean architecture principles and real-world testing practices. 
This project includes Functional UI tests, Navigation tests, Security tests, Page Object Model implementation, Reusable helpers, async/await architecture, Clean and maintainable structure
Tech Stack: C#, Playwright, xUnit, Page Object Model, Async/Await
Project Structure:
- /Pages: Contains Page Object Model classes representing different pages of the application.
- /Helpers: Contains reusable helper methods for common actions and utilities.
- /Tests: Contains test classes organized by test type (Functional, Navigation, Security).
- /Fixtures: Contains setup and teardown logic for test fixtures.
- /Models: Contains data models used in tests.
- /Config: Contains configuration files for test settings and environment variables.
- Readme.md: This file is providing an overview of the project and its structure.
- SauceDemoTests.csproj: The project file for the C# test project, defining dependencies and build settings.

How to Run the Tests:
1. Clone the repository to your local machine.
2. Open the solution in Visual Studio or your preferred C# IDE.
3. Restore NuGet packages to ensure all dependencies are installed. (dotnet restore)
4. Install playwright browsers by running the following command in the terminal:
   dotnet tool install --global Microsoft.Playwright.CLI
   playwright install
5. Build the solution to ensure there are no compilation errors. (dotnet build)
6. Run the tests using the test runner in your IDE or via command line: dotnet test
7. Test results will be displayed in the test runner output, and any failed tests will provide detailed information for debugging.