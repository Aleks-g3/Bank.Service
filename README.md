# Bank.Service Microservice

[![CI](https://github.com/Aleks-g3/Bank.Service/actions/workflows/ci.yml/badge.svg)](https://github.com/Aleks-g3/Bank.Service/actions/workflows/ci.yml)

## Overview

A **.NET 11** microservice that returns the actions allowed for a payment card,
based on its type, status and whether a PIN is set. The card lookup sits behind
`ICardRepository` with an in-memory implementation, so a real backend can be
added without touching the business rules.

## Features

- REST API for querying the allowed actions of a card.
- Clean layering: Domain, Application and API projects.
- Repository abstraction with configurable simulated latency (zero in tests).
- Global error handling with generic `ProblemDetails` (no exception details leaked).
- Card numbers masked in logs.
- **16 automated tests** (9 unit + 7 API integration).
- OpenAPI/Swagger documentation.
- CI on every push and pull request.

## Getting started

Requirements: **.NET 11 SDK**. An IDE is optional — the CLI is enough.

```bash
dotnet run --project Bank.Service.API
```

Swagger UI is available at `/swagger` (see `Properties/launchSettings.json` for
the exact port). The API has no database or external dependencies.

## API usage

**GET** `/api/cards/{userId}/{cardNumber}/allowed-actions`

Returns the allowed action names for the card, for example:

```json
["Action3", "Action4", "Action9"]
```

- `400` when `userId` or `cardNumber` is missing.
- `404` when the card is unknown or has no allowed actions.
- `500` returns a generic `ProblemDetails` body.

## Testing

```bash
dotnet test Bank.Service.sln
```

This runs the unit tests (`Bank.Service.Tests`) and the in-process API tests
(`Bank.Service.ApiTests`): **16 tests total**. CI runs the same command plus the
Release build.

## Project structure

- `Bank.Service.Domain` — domain models and enums.
- `Bank.Service.Application` — `ICardRepository`, in-memory card data and `CardActionRules`.
- `Bank.Service.API` — ASP.NET Core Web API, controller and exception handling.
- `Bank.Service.Tests` — unit tests.
- `Bank.Service.ApiTests` — API integration tests.

## Logging

- Requests and errors are logged to the console.
- Bad requests are logged at Information level.
- Unhandled exceptions are logged at Error level.
- Card numbers are masked before logging.

## License

MIT
