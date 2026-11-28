# Contributing to EdgeWatch Platform

Thank you for contributing to the **EdgeWatch Platform**. This guide summarizes the engineering practices and the workflow of the WebRunners team.

---

## 1. Development Principles

- **C# 14 & .NET 10:** primary constructors, collection expressions, file-scoped namespaces, pattern matching and nullable reference types enabled.
- **Domain-Driven Design (DDD):**
  - One bounded context per business capability: `Iam`, `Equipment`, `Traceability`, `ProcessMonitoring`, `FaultDiagnosis`, `Reporting` and the `Shared` kernel.
  - Aggregate roots extend `AggregateRoot`, protect their invariants and record domain events (`IEvent`).
  - Contexts talk to each other only through anti-corruption-layer facades (`I<Context>ContextFacade`) and domain events.
- **CQRS:** command services (write side) and query services (read side) are separate contracts; cross-cutting concerns live in Cortex.Mediator pipeline behaviors (`LoggingCommandBehavior`, `ExceptionHandlingCommandBehavior`, `TransactionCommandBehavior`).
- **Result pattern:** command services return `Result<T>` with a domain `Error` instead of throwing exceptions for expected business failures. Controllers translate failures into RFC 9457 problem details localized by `Accept-Language`.
- **REST:** routes live under `/api/v1` in kebab-case. Collections owned by an organization are scoped to the signed-in user's organization (never by an `organizationId` query parameter); collections owned by another resource are nested (`/hvof-systems/{id}/recipes`, `/customers/{id}/recuperations`, `/recuperations/{id}/spray-sessions`).

---

## 2. Conventional Commits

All commits follow the [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) specification:

```
<type>(<scope>): <short description>
```

### Commit Types
- `feat`: a new feature or endpoint.
- `fix`: a bug fix.
- `refactor`: code restructuring without changing external behavior.
- `test`: adding or correcting tests.
- `docs`: documentation-only changes.
- `chore`: maintenance tasks, dependency updates or configuration changes.

### Scopes
`iam`, `equipment`, `traceability`, `process-monitoring`, `fault-diagnosis`, `reporting`, `shared`, `persistence`, `openapi`, `release`.

---

## 3. Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/) (pinned by `global.json`)
- MySQL 8.x (local server or Docker container)
- `dotnet-ef` (`dotnet tool install --global dotnet-ef`)
- JetBrains Rider or your preferred .NET IDE

### Run locally
```bash
setx EDGEWATCH_DB_PASSWORD "<mysql root password>"   # Windows; open a new terminal afterwards
cd EdgeWatchPlatform.API
dotnet run
```
The API listens on `http://localhost:5262` and the Scalar documentation is served at `/scalar`. Pending migrations are applied on startup.

### Add a migration
```bash
cd EdgeWatchPlatform.API
dotnet ef migrations add <Name> --output-dir Shared/Infrastructure/Persistence/EntityFrameworkCore/Migrations
```
Migrations are versioned together with the code that needs them.

---

## 4. Git Flow

- `main` holds released versions only; every release is tagged `vX.Y.Z`.
- `develop` is the integration branch.
- Work happens in `feature/<kebab-case-name>` branches started from `develop` and merged back with a merge commit (`--no-ff`).
- Releases are prepared in `release/X.Y.Z` (version bump in the `.csproj` and `CHANGELOG.md`) and merged into `main` and `develop`.
- Urgent fixes on `main` go through `hotfix/X.Y.Z`.
- Feature, release and hotfix branches are kept after merging.

---

## 5. Pull Requests

- Keep each pull request focused on one feature or fix.
- Update `README.md`, `CHANGELOG.md` and `docs/adrs.md` when the change affects endpoints, configuration or an architectural decision.
- Make sure `dotnet build` succeeds and the Scalar documentation renders every new endpoint.

---

## 6. Code Style

- Follow the existing folder layout per bounded context: `Domain`, `Application`, `Infrastructure`, `Interfaces`.
- Resources are immutable `record`s; assemblers (`*FromResourceAssembler`, `*FromEntityAssembler`) are the only place where resources and domain objects meet.
- Queries have no side effects; commands are explicit (`POST`, `PUT`, `PATCH`).
- Document every public endpoint with `<summary>`, `[EndpointSummary]` and `[ProducesResponseType]`.
