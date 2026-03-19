# Smart Router – Dynamic Application Launcher (C#)

## Overview
Smart Router is a C# application designed to dynamically launch external programs based on incoming URL parameters.

It acts as a routing layer between a source system and multiple target applications, allowing flexible configuration without modifying the code.

---

## Key Features

- Dynamic application routing based on `TOPIC`
- Argument parsing from URL query parameters
- Configurable argument formatting
- Environment validation (QA / PROD)
- External application launching via Process
- Logging system (trace, error, history)
- Context file generation (`.txt`)

---

## Technologies Used

- C# (.NET)
- Windows Forms / Console
- Oracle (optional depending on use case)
- Configuration via App.config
- Regex (argument parsing)
- Process API (external execution)

---

## How It Works

1. The application receives a URL as input argument  
2. It extracts:
   - `TOPIC`
   - parameters (query string)
3. It looks up the corresponding application and argument format in `App.config`
4. It replaces placeholders with real values
5. It validates the environment
6. It launches the target application with formatted arguments
7. It logs the execution and generates a context file

---

## Configuration

### App.config

All routing logic is defined in `App.config`.

Example:

```xml
<add key="example_topic" value="C:\Path\To\App.exe||arg1 arg2 arg3" />
```
Format:

```
TOPIC = ApplicationPath || ArgumentFormat
```
## Logging System

Three types of logs are supported:

- log → errors

- trace → execution details

- historique → application usage

Logs can be enabled/disabled in configuration.

## Environment Handling

The application checks that:

  - the environment from the URL

  - matches the local environment

This prevents launching applications in the wrong context.

## Context File

A .txt file is generated containing all parameters:
```
[CONTEXT]
KEY=VALUE
KEY=VALUE
```
This file can be used by the target application.

## Error Handling

The application uses standardized error codes.

See full documentation:
```
error-codes.md
```
## Example Flow

Input:
```
smartrouter://?TOPIC=test&USER=John&PN=123
```
Result:

- Application is resolved from config

- Arguments are formatted

- Target application is launched

## Project Structure

```
/Smart_Router
├── Properties/
│   ├── launchSettings.json
│   ├── Settings.Designer.cs
│   └── Settings.settings
├── Program.cs
├── Smart_Router_MSG.cs
├── LOGS.cs
├── App.config
├── README.md
├── error-codes.md
```
## Best Practices

- Always use parameterized configuration

- Validate all incoming arguments

- Keep logs enabled for debugging

- Separate environments clearly (QA / PROD)
