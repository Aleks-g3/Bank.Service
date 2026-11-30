# Bank.Service Microservice

## Overview
Bank.Service is a C#/.NET 11 microservice for validating allowed actions on payment cards. It is designed for reliability, extensibility, and ease of integration.

## Features
- REST API for querying allowed actions for cards
- Modular architecture: Domain, Application, API layers
- Robust error handling and logging
- Input validation and edge case management
- Automated unit tests
- OpenAPI/Swagger documentation

## Getting Started

### Prerequisites
- .NET 11 SDK
- Visual Studio 2022

### Setup
1. Clone the repository.
2. Build the solution in Visual Studio 2022.
3. Run the API project (`Bank.Service.API`).
4. Access Swagger UI at `/swagger`.

## API Usage

**GET** `/api/cards/{userId}/{cardNumber}/allowed-actions`

Returns allowed actions for the specified card.

## Logging
- All requests and errors are logged to the console.
- Bad requests and request parameters are logged at Information level.
- Unhandled exceptions are logged at Error level.

## Testing
- Run unit tests in the `Bank.Service.Tests` project.
- Run API integration tests in the `Bank.Service.ApiTests` project.
- Use `dotnet test` or Visual Studio Test Explorer.

## Project Structure
- `Bank.Service.Domain` � Domain models and enums
- `Bank.Service.Application` � Business logic and services
- `Bank.Service.API` � ASP.NET Core Web API
- `Bank.Service.Tests` � Unit tests
- `Bank.Service.ApiTests` � API integration tests

## License
MIT