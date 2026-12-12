# Student API – Audit & Error Logging

## Project Overview
An ASP.NET Core Web API demonstrating structured logging using Serilog. The application records student activities, warnings, and unexpected errors in the console and daily rolling log files.

## Technologies Used
- C#
- ASP.NET Core Web API
- .NET 10
- Serilog
- ILogger<T>
- Swagger

## NuGet Packages
- Serilog.AspNetCore
- Serilog.Sinks.Console
- Serilog.Sinks.File

## Features
- Log successful student lookups.
- Log warnings when student records are not found.
- Capture unexpected exceptions.
- Write logs to the console.
- Store logs in daily rolling files.

## Log File Location
logs/student-api-.txt

## How to Run

```bash
dotnet restore
dotnet build
dotnet run
```

Open Swagger and test the student endpoints.

## Learning Objective
To understand structured logging, dependency injection, ILogger<T>, Serilog configuration, log levels, and persistent file logging in ASP.NET Core Web API.
