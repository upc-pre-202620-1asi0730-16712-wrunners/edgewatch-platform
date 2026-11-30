# EdgeWatch Platform

REST API of **EdgeWatch**, the platform by **WebRunners** for the traceability and process monitoring of HVOF thermal-spray component recuperation. Built with ASP.NET Core 10, Entity Framework Core 10 and MySQL, following Domain-Driven Design with one bounded context per business capability.

## Bounded contexts

| Context | Aggregates | Endpoints |
|---|---|---|
| **Equipment** | `HvofSystem` (subsystems, parts, controllers with their tags), `Recipe` (parameters, applicabilities) | `/hvof-systems`, `PATCH /hvof-systems/{id}/status`, `/hvof-systems/{id}/subsystems`, `/hvof-systems/{id}/subsystems/{id}/parts`, `/hvof-systems/{id}/controllers`, `POST /hvof-systems/{id}/controllers/{id}/tag-imports`, `GET .../controllers/{id}/tags`, `PUT .../controllers/{id}/tag-mappings/{tagId}`, `/hvof-systems/{id}/recipes`, `/recipes/{id}`, `PATCH /recipes/{id}/status` |
| **Process Monitoring** | `SpraySession` (frozen recipe bands), `ProcessReading` | `/spray-sessions`, `/recuperations/{id}/spray-sessions`, `/hvof-systems/{id}/spray-sessions?from=&to=`, `PATCH /spray-sessions/{id}`, `/spray-sessions/{id}/readings`, `/spray-sessions/{id}/deviations` |
| **Fault Diagnosis** | `FaultRule`, `FaultCase` (recurrence) | `/fault-rules`, `/fault-cases?spraySessionId=&status=&hvofSystemId=&parameter=&recurring=`, `GET /fault-cases/frequency?from=&to=`, `PATCH /fault-cases/{id}` |
| **Traceability** | `Customer`, `RecoveredComponent`, `Recuperation`, `FieldReturn` | `/customers`, `/customers/{id}/components`, `/customers/{id}/recuperations`, `/components` (supplier's customers or, for an asset owner, every linked customer), `/components/{id}/field-returns`, `GET /components/{id}/history`, `/recuperations`, `PATCH /recuperations/{id}` |
| **Reporting** | `ReportTemplate` (sections, widgets), `GeneratedReport` | `/report-templates`, `PATCH /report-templates/{id}/status`, `/generated-reports`, `POST /recuperations/{id}/quality-certificate`, `GET /components/{id}/quality-certificates`, `GET /reports/pcr-compliance?groupBy=&from=&to=` |
| **Notifications** | `Alert`, `NotificationPreference`, `NewsletterSubscription` | `GET /alerts?status=&severity=`, `GET /alerts/{id}`, `PATCH /alerts/{id}/attention`, `GET`/`PUT /notification-preferences`, `POST /newsletter/subscriptions` (anonymous) |
| **Billing** | `Plan`, `Subscription` | `GET /plans`, `GET /plans/{id}`, `POST /subscriptions`, `GET /subscriptions`, `GET /subscriptions/{id}` |
| **IAM** | `Organization`, `User`, `Role` | `POST /users` (sign-up), `POST /tokens` (sign-in), `GET /roles`, `GET /users` (signed-in organization), `GET /users/me`, `PUT /users/{id}/roles` |

All routes live under `/api/v1` in kebab-case. Every endpoint except sign-up, sign-in, roles and the newsletter subscription requires `Authorization: Bearer <token>`.

## Architecture

Each bounded context has the layers `Domain` (aggregates, entities, value objects, commands, queries, events, repository contracts), `Application` (command and query services, event handlers, outbound services and the anti-corruption-layer facade), `Infrastructure` (EF Core configuration and repositories, hashing, tokens, middleware) and `Interfaces` (REST controllers, resources, assemblers and the ACL contract).

- **Results and errors:** command services return `Result<T>` with a domain `Error` and the context error enum; `ProblemDetailsFactory` turns failures into RFC 9457 problem details localized in English and Spanish (`Accept-Language`).
- **Domain events:** aggregates extend `AggregateRoot` and record `IEvent`s; `DispatchDomainEventsInterceptor` publishes them through Cortex.Mediator when the unit of work is saved, repeating the scan so that events raised by handlers are dispatched in the same unit of work. Fault Diagnosis opens cases by handling Process Monitoring's `OutOfBandReadingDetectedEvent`; Notifications raises alerts from `OutOfBandReadingDetectedEvent`, `FaultCaseOpenedEvent`, `RecurringFaultPatternDetectedEvent` and `PrematureFailureDetectedEvent`.
- **Alerts and e-mail:** alerts are addressed to a role (`ROLE_HVOF_OPERATOR`, `ROLE_MAINTENANCE_SUPERVISOR`, `ROLE_QUALITY_ENGINEER`, `ROLE_RELIABILITY_ENGINEER`) and listed to the users holding it; the e-mail channel (Mailchimp Transactional) follows each user's `NotificationPreference`. Without Mailchimp keys the alerts stay in-platform (`emailDelivery = NOT_CONFIGURED`).
- **Field performance:** a `FieldReturn` compares the service life of a delivered component (hourmeter at return minus hourmeter at entry of the delivering recuperation) with the component's PCR target; premature failures keep the origin spray sessions and the PCR compliance report groups the returns by supplier, machine model or component type.
- **Reporting:** templates describe branding, page setup and ordered sections of widgets (variable, aggregation, view); the web application renders the PDF from them and registers each generated report. Standard templates are seeded per organization on the first request.
- **Context integration:** bounded contexts talk to each other only through the context facades (`IIamContextFacade`, `IEquipmentContextFacade`, `ITraceabilityContextFacade`, `IProcessMonitoringContextFacade`, `IBillingContextFacade`) consumed by `External<Context>Service` outbound services.
- **Persistence:** snake_case pluralized tables, audit timestamps by interceptor, migrations applied on startup.

## Requirements

- .NET SDK 10
- MySQL 8.x
- `dotnet-ef` (`dotnet tool install --global dotnet-ef`)

## Getting started

```bash
setx EDGEWATCH_DB_PASSWORD "<mysql root password>"   # Windows; open a new terminal afterwards
cd EdgeWatchPlatform.API
dotnet run
```

The API listens on `http://localhost:5262`; the Scalar documentation is at `http://localhost:5262/scalar`. The database `edgewatch-wa` and its tables are created by the migrations on the first run.

### Adding a migration

```bash
cd EdgeWatchPlatform.API
dotnet ef migrations add <Name> --output-dir Shared/Infrastructure/Persistence/EntityFrameworkCore/Migrations
```

## Configuration

| Setting | Where | Notes |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `appsettings.*.json` | `%VAR%` placeholders are expanded from environment variables |
| `TokenSettings:Secret` | `appsettings.*.json` | JWT signing key (`%EDGEWATCH_JWT_SECRET%` in production) |
| `Cors:AllowedOrigins` | `appsettings.*.json` | Origins of the web application |
| `FaultDiagnosis:RecurrenceThreshold` / `RecurrencePeriodDays` | `appsettings.json` | Cases of the same system, parameter and band that make a pattern recurring, and the window in days (3 / 30) |
| `Mailchimp:TransactionalApiKey`, `FromEmail`, `FromName` | `appsettings.json` → `%MAILCHIMP_TRANSACTIONAL_API_KEY%`, `%MAILCHIMP_FROM_EMAIL%` | E-mail channel of the alerts (optional) |
| `Mailchimp:ApiKey`, `ServerPrefix`, `AudienceId` | `appsettings.json` → `%MAILCHIMP_API_KEY%`, `%MAILCHIMP_SERVER_PREFIX%`, `%MAILCHIMP_AUDIENCE_ID%` | Newsletter audience of the landing page (optional; without them `POST /newsletter/subscriptions` answers 503) |

## Documentation

- `docs/adrs.md`: architecture decision records.
- `CONTRIBUTING.md`: development principles, commit conventions and Git Flow.
- `LICENSE.md`: MIT license.

## Docker

```bash
docker build -t edgewatch-platform .
```
