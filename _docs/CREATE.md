|              |                                                       |
| ------------ | ----------------------------------------------------- |
| Copyright    | © 2026 VEXIT ® , Tomorrow is today... , www.vexit.com |
| Author       | Vex Tatarevic                                         |
| Date Created | 2026-03-10                                            |
| Date Updated |                                                       |

# Vexit Library - Creation Guide

## Create Workspace

Open terminal (GitBash on Windows) and type commands to create workspace

```bash
mkdir ~/dev/
cd ~/dev
mkdir -p Vexit/src Vexit/tests Vexit/_docs
```

Your project structure should now be:
```
~/dev/Vexit/
├── _docs/
├── src/
└── tests/
```

## Create .NET Class Library Project

```bash
dotnet new classlib -o Vexit/src -n Vexit

rm Vexit/src/Class1.cs # Remove default class file
```


## Generate .gitignore file

```bash
dotnet new gitignore --output Vexit/src
```

## Set Initial Version

```bash
sed -i '/<\/PropertyGroup>/i\    <Version>1.0.0<\/Version>' Vexit/src/Vexit.csproj # Add version to Vexit.csproj
```


## Add Documentation Generation

```bash
sed -i '/<\/PropertyGroup>/i\    <GenerateDocumentationFile>true<\/GenerateDocumentationFile>' Vexit/src/Vexit.csproj # Generate XML doc file for IntelliSense tooltips
sed -i '/<\/PropertyGroup>/i\    <!-- TODO: Add XML comments across public API and re-enable these warnings. -->' Vexit/src/Vexit.csproj
sed -i '/<\/PropertyGroup>/i\    <NoWarn>$(NoWarn);1591;1570;1572;1573;1587<\/NoWarn>' Vexit/src/Vexit.csproj # Suppress XML-comment warning noise for now
```

## Build

```bash
dotnet build Vexit/src
```

## Create Test Project

```bash
Vexit.Scripts/create-dotnet-unittests-project.sh Vexit/src Vexit/tests
```


## Create Test Project Manually

- Create the test project in the `Vexit/tests` output folder:

  ```bash
  dotnet new classlib --name Vexit.Tests --output Vexit/tests
  ```

### Generate .gitignore file

```bash
dotnet new gitignore --output Vexit/tests/
```

- You should see the .gitignore file generated in the root of the test project.

### Add NuGet Packages

```bash
dotnet add Vexit/tests/ package Microsoft.NET.Test.Sdk                   # Test SDK required for .NET compatibility with test frameworks
dotnet add Vexit/tests/ package xunit                                     # xUnit testing framework
dotnet add Vexit/tests/ package xunit.runner.visualstudio                 # Test runner for Visual Studio and dotnet test
dotnet add Vexit/tests/ package Moq                                       # Mocking framework for creating test doubles and isolating dependencies
dotnet add Vexit/tests/ package FluentAssertions                          # Fluent API for more readable and expressive test assertions
```

- Verify project contains the added packages:

  ```bash
  dotnet list Vexit/tests/ package
  ```

  > **Note:** We use `classlib` template and add xUnit packages manually, instead of creating from `xunit` template (dotnet new xunit), to make sure xUnit version is the latest available. `Microsoft.NET.Test.Sdk` is required for .NET 9.0 compatibility with Moq and other test dependencies.

### Add Project References

- Add project reference to Vexit library:

  ```bash
  dotnet add Vexit/tests/ reference Vexit/src/Vexit.csproj
  ```

### Build Test Project

```bash
dotnet build Vexit/tests/
```

- You should see a successful build output.

## Run Tests

Below are a few different ways to run tests:

- Run tests - this command shows just the summary of the test execution

  ```bash
  dotnet test Vexit/tests/
  ```
- Run tests list - shows all test names

  ```bash
  dotnet test Vexit/tests/ --list-tests
  ```

- Run tests with detailed console output

  ```bash
  dotnet test Vexit/tests/ --logger "console;verbosity=normal"
  ```

- Run tests and generate an HTML report inside `TestResults/TestResults.html`

  ```bash
  dotnet test Vexit/tests/ --logger "html;LogFileName=TestResults.html"
  ```


---

*© 2026 VEXIT ® | Tomorrow is today...® | [www.vexit.com](https://www.vexit.com)*