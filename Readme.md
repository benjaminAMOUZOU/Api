# API

This directory contains the ASP.NET Core Web API project for the .NET application.

## Requirements

- Install the .NET SDK version required by the project. Check the project file (`.csproj`) or a `global.json` for the target version.

## Run the API

From this directory, restore dependencies and start the application:

```bash
dotnet restore
dotnet run
```

The console output shows the addresses where the API is listening. If Swagger/OpenAPI is configured, visit `/swagger` at the local address to inspect and try the available endpoints.

## Build and test

```bash
dotnet build
dotnet test
```

Run the commands from the solution directory if the solution or test projects are located elsewhere.

## Configuration

Application settings are managed through the project's configuration files and environment variables. Keep credentials and other secrets out of source control; provide them through a secure local or deployment-specific configuration source.

## API documentation

Refer to the endpoint definitions in the source code or the generated OpenAPI documentation for routes, request formats, and response details.
