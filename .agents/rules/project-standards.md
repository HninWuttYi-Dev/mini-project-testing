---
trigger: always_on
---

# Project Standards & Security Rules

Follow these rules whenever creating or modifying any .NET project in this repository:

## 1. Security & Git Hygiene (Mandatory)
- **Never commit secrets**: No database passwords, SMTP credentials, API keys, service account JSONs, or tokens in git-tracked files.
- **Configuration**: Keep `appsettings.json` with empty placeholders (`""`) and put real local connection strings/credentials in `appsettings.Development.json` (which is gitignored).
- **Use `IConfiguration`**: Read settings via `IConfiguration` rather than custom `.env` file-parsing loops in `Program.cs`.
- **Gitignore check**: Ensure `.gitignore` excludes `appsettings.Development.json`, `.env`, `firebase-service-account.json`, `logs/`, `*.log`, `bin/`, and `obj/` before committing.

## 2. Architecture & Domain Pattern
- **Thin Controllers**: Controllers only handle HTTP request/response and map `Result<T>` to HTTP status codes (`200`, `400`, `404`, `409`). Keep `AppDbContext` queries and business logic out of controllers.
- **Domain Layer**: Combine Data Access (`AppDbContext`) and Business Logic in `Domain/Features/<Feature>Features/`.
- **One Endpoint, One Request, One Response**: Place dedicated `*RequestModel` and `*ResponseModel` classes in a separate `Domain/Models/` folder.
- **Result Pattern**: Use `Result<T>` (`Success` / `Failure` with `ErrorType`) for predictable business errors (validation, not found, conflict). Let unexpected system errors throw exceptions.
- *(See `.agents/skills/domain-result-pattern/SKILL.md` for templates.)*

## 3. .NET 10 & Scalar Defaults
- Target `net10.0`.
- In Development mode, configure `AddOpenApi()`, `MapOpenApi()`, `MapScalarApiReference()`, and redirect `/` to `/scalar/v1` so the root URL opens Scalar UI cleanly.
