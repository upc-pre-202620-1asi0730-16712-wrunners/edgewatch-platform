# Architecture Decision Records (ADRs)

This document records the key architectural decisions made for the **EdgeWatch Platform**, detailing the context, the decision and its consequences.

---

## ADR Index

1. [ADR-001: Domain-Driven Design with one bounded context per capability](#adr-001-domain-driven-design-with-one-bounded-context-per-capability)
2. [ADR-002: CQRS with Cortex Mediator pipeline behaviors](#adr-002-cqrs-with-cortex-mediator-pipeline-behaviors)
3. [ADR-003: Result pattern and typed domain errors](#adr-003-result-pattern-and-typed-domain-errors)
4. [ADR-004: Entity Framework Core with MySQL, snake_case naming and auditing](#adr-004-entity-framework-core-with-mysql-snake_case-naming-and-auditing)
5. [ADR-005: Domain events dispatched by a save-changes interceptor](#adr-005-domain-events-dispatched-by-a-save-changes-interceptor)
6. [ADR-006: Built-in OpenAPI with Scalar API reference](#adr-006-built-in-openapi-with-scalar-api-reference)
7. [ADR-007: JWT authentication with a custom authorization middleware](#adr-007-jwt-authentication-with-a-custom-authorization-middleware)
8. [ADR-008: Migrations applied on startup](#adr-008-migrations-applied-on-startup)
9. [ADR-009: RFC 9457 problem details localized by Accept-Language](#adr-009-rfc-9457-problem-details-localized-by-accept-language)
10. [ADR-010: Anti-corruption-layer context facades](#adr-010-anti-corruption-layer-context-facades)
11. [ADR-011: Collections scoped to the signed-in organization and nested resources](#adr-011-collections-scoped-to-the-signed-in-organization-and-nested-resources)
12. [ADR-012: Notifications as a bounded context fed by domain events](#adr-012-notifications-as-a-bounded-context-fed-by-domain-events)
13. [ADR-013: Billing with a seeded plan catalog and one active subscription per organization](#adr-013-billing-with-a-seeded-plan-catalog-and-one-active-subscription-per-organization)
14. [ADR-014: Field returns and PCR compliance computed in the domain](#adr-014-field-returns-and-pcr-compliance-computed-in-the-domain)
15. [ADR-015: Controller tag mapping proposed by keyword heuristics](#adr-015-controller-tag-mapping-proposed-by-keyword-heuristics)

---

## ADR-001: Domain-Driven Design with one bounded context per capability

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
EdgeWatch covers several business capabilities (identity, equipment, traceability, process monitoring, fault diagnosis and reporting) with their own vocabulary and invariants. A single flat model would couple them and make the rules hard to locate.

### Decision
Structure the platform into the bounded contexts `Iam`, `Equipment`, `Traceability`, `ProcessMonitoring`, `FaultDiagnosis`, `Reporting` and a `Shared` kernel. Each context has the layers `Domain`, `Application`, `Infrastructure` and `Interfaces`. Aggregate roots (`Organization`, `User`, `HvofSystem`, `Recipe`, `Customer`, `RecoveredComponent`, `Recuperation`, `SpraySession`, `FaultRule`, `FaultCase`, `ReportTemplate`, `GeneratedReport`) extend `AggregateRoot` and protect their invariants.

### Consequences
- **Positive:** clear ownership of every rule, independent evolution of each context.
- **Negative:** more scaffolding (resources, assemblers, commands, queries) per use case.

---

## ADR-002: CQRS with Cortex Mediator pipeline behaviors

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
Mixing reads and writes in the same service produces repetitive transaction handling and makes read paths carry write concerns.

### Decision
Separate command services (`I<Aggregate>CommandService`) from query services (`I<Aggregate>QueryService`). Commands run through Cortex.Mediator pipeline behaviors: `LoggingCommandBehavior`, `ExceptionHandlingCommandBehavior` and `TransactionCommandBehavior` (which completes the unit of work).

### Consequences
- **Positive:** no `try/catch` or `CompleteAsync()` boilerplate in command services; queries stay side-effect free.
- **Negative:** one more abstraction to learn for new contributors.

---

## ADR-003: Result pattern and typed domain errors

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
Throwing exceptions for expected business failures (duplicates, invalid transitions, missing references) hides the outcomes of a use case and makes controllers guess the HTTP status.

### Decision
Command services return `Result<T>` with a domain `Error` (`Error.NotFound`, `Error.Conflict`, `Error.Validation`, `Error.Unauthorized`, `Error.Failure`) declared in static classes per context (`IamErrors`, `EquipmentErrors`, `ProcessMonitoringErrors`, ...). Controllers map the error to the status code through the context's action-result assembler.

### Consequences
- **Positive:** explicit outcomes, consistent status codes, testable services.
- **Negative:** every failure needs an entry in the error catalog and its localized message.

---

## ADR-004: Entity Framework Core with MySQL, snake_case naming and auditing

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
The platform persists to MySQL on Azure. Table and column names must be stable and readable from SQL tools, and every row needs creation and update timestamps.

### Decision
Use EF Core with `MySql.EntityFrameworkCore`, an `AppDbContext` that applies one configuration per context, `UseSnakeCaseNamingConvention()` with pluralized table names, and an auditing interceptor that fills `CreatedDate`/`UpdatedDate` on the `*Audit` partial classes.

### Consequences
- **Positive:** predictable schema, auditing without touching the aggregates.
- **Negative:** MySQL-specific conversions (for example `DateOnly` columns) must be declared explicitly.

---

## ADR-005: Domain events dispatched by a save-changes interceptor

- **Status:** Accepted
- **Date:** 2026-11-07

### Context
Reactions such as opening a fault case when a reading is out of band, or seeding defaults when an organization signs up, must not be hard-wired into the command service that produced the change.

### Decision
Aggregates record `IEvent`s in memory; `DispatchDomainEventsInterceptor` publishes them through Cortex.Mediator when the unit of work is saved. Handlers live in `Application/Internal/EventHandlers` of the consuming context (`OutOfBandReadingDetectedEventHandler`, `UserRegisteredEventHandler`, ...).

### Consequences
- **Positive:** producers do not know their consumers; reactions are easy to add.
- **Negative:** the reaction runs in the same transaction, so a failing handler fails the command.

---

## ADR-006: Built-in OpenAPI with Scalar API reference

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
The team needs browsable documentation of every endpoint for the web application developers and the course reviews.

### Decision
Use the built-in `Microsoft.AspNetCore.OpenApi` document generation and serve it with `Scalar.AspNetCore` at `/scalar`, tagging controllers per resource and documenting each endpoint with `[EndpointSummary]` and `[ProducesResponseType]`.

### Consequences
- **Positive:** documentation generated from the code, no Swashbuckle dependency.
- **Negative:** XML comments must be kept up to date.

---

## ADR-007: JWT authentication with a custom authorization middleware

- **Status:** Accepted
- **Date:** 2026-11-10

### Context
Sign-in must return a bearer token and every protected endpoint must know the signed-in user and their organization.

### Decision
`TokenService` issues JWTs signed with `TokenSettings:Secret` (read from the environment in production). `RequestAuthorizationMiddleware` validates the token and loads the `User` into `HttpContext.Items["User"]`; the custom `[Authorize]`/`[AllowAnonymous]` attributes guard the controllers.

### Consequences
- **Positive:** controllers obtain the organization of the request from the token instead of trusting client input.
- **Negative:** the middleware must stay aligned with the token claims.

---

## ADR-008: Migrations applied on startup

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
The platform is deployed to Azure App Service from GitHub Actions; there is no separate step to run schema changes.

### Decision
Version the EF Core migrations in `Shared/Infrastructure/Persistence/EntityFrameworkCore/Migrations` and call `Database.Migrate()` on startup, followed by the role seeding command.

### Consequences
- **Positive:** every deployment brings the schema to the version the code expects.
- **Negative:** destructive migrations must be reviewed carefully before merging.

---

## ADR-009: RFC 9457 problem details localized by Accept-Language

- **Status:** Accepted
- **Date:** 2026-11-03

### Context
The web application is bilingual (English and Spanish) and needs machine-readable error responses.

### Decision
Every failure is returned as an RFC 9457 `ProblemDetails` built by `ProblemDetailsFactory` (or `LocalizedProblemDetails` for simple cases) with the title and detail resolved from the `.resx` resources (`ErrorMessages`, `CommonMessages`, `SharedResource`) according to `Accept-Language`; the global exception handler produces the same shape for unexpected errors.

### Consequences
- **Positive:** one error contract for the whole API, messages in the user's language.
- **Negative:** every new error needs its English and Spanish entries.

---

## ADR-010: Anti-corruption-layer context facades

- **Status:** Accepted
- **Date:** 2026-11-10

### Context
Process Monitoring needs the active recipe of an HVOF system and the organization of a recuperation; Fault Diagnosis and Reporting need data owned by other contexts.

### Decision
Each context that is consumed by another exposes an `I<Context>ContextFacade` in `Interfaces/Acl` implemented in `Application/Acl`; consumers depend on it only through an `External<Context>Service` in `Application/Internal/OutboundServices/Acl`. Facades exchange primitives and sentinel values, never aggregates.

### Consequences
- **Positive:** contexts stay decoupled and could be extracted later.
- **Negative:** a second translation layer for every cross-context query.

---

## ADR-011: Collections scoped to the signed-in organization and nested resources

- **Status:** Accepted
- **Date:** 2026-11-28

### Context
The first version exposed collections such as `GET /users?organizationId=` and `GET /recipes?hvofSystemId=`. The identifier of the organization already travels in the token, and a required query parameter is not a RESTful way to express that a collection belongs to another resource.

### Decision
- Collections owned by an organization (`/users`, `/hvof-systems`, `/customers`, `/recuperations`, `/spray-sessions`, `/fault-rules`, `/report-templates`, `/generated-reports`) are resolved from the signed-in user's organization (`HttpContext.Items["User"]`) and take no `organizationId` parameter.
- Collections owned by another resource are nested resources with their own controller: `GET /hvof-systems/{id}/recipes`, `GET /customers/{id}/components`, `GET /customers/{id}/recuperations`, `GET /recuperations/{id}/spray-sessions`. A missing parent answers `404`.
- Optional query parameters remain only for filters that are not identifiers of a parent resource (`?band`, `?status`, `?reportKind`).

### Consequences
- **Positive:** a client cannot read another organization's data by changing a parameter; the API reads as a hierarchy of resources.
- **Negative:** the web application must update the calls that passed `organizationId`, `hvofSystemId`, `customerId` or `recuperationId`.

## ADR-012: Notifications as a bounded context fed by domain events

- **Status:** Accepted
- **Date:** 2026-11-30

### Context
Operators, maintenance supervisors, quality engineers and reliability engineers must be told about deviations, fault cases, recurring patterns and premature failures (US31, US32, US43, US51) without the producing contexts knowing who listens.

### Decision
- A `Notifications` bounded context owns `Alert` (addressed to a role of an organization, `GENERATED → ATTENDED`), `NotificationPreference` (channels and alert types per user) and `NewsletterSubscription`.
- Alerts are raised only by event handlers of other contexts' domain events; repeated alerts of the same source and reference are suppressed for five minutes.
- `DispatchDomainEventsInterceptor` re-scans the change tracker so that events raised by handlers (a fault case opened from a reading, an alert raised from a fault case) are dispatched inside the same unit of work.
- The e-mail channel is an outbound service (`IAlertEmailService`, Mailchimp Transactional) that never breaks the operation that raised the alert; the newsletter audience uses the Mailchimp Marketing API.

### Consequences
- **Positive:** producing contexts stay unaware of notifications; recipients are resolved by role through `IIamContextFacade`; the platform works without Mailchimp keys.
- **Negative:** e-mail delivery runs inside the saving unit of work, so a slow provider delays the request (bounded by a 10 s timeout).

## ADR-013: Billing with a seeded plan catalog and one active subscription per organization

- **Status:** Accepted
- **Date:** 2026-11-30

### Context
The web application served plans and subscriptions from a fake API (US05, US06). The platform must own them and validate that a plan fits the organization type.

### Decision
- `Plan` is a catalog aggregate seeded on startup (ids match the web application) and `Subscription` lasts one year; selecting a plan cancels the previous `ACTIVE` subscription and an `ACTIVE` subscription past its end date is reported `EXPIRED` on read.
- `POST /subscriptions` takes only the `planId`; the organization comes from the token and its type from `IIamContextFacade`, so OPERATOR plans are only for recuperation suppliers and ASSET_OWNER plans for asset owners.

### Consequences
- **Positive:** no payment data is stored; the compatibility rule lives in the `Plan` aggregate; `IBillingContextFacade.HasActiveSubscription` is available to gate features.
- **Negative:** renewals and payments are out of scope; prices are fixed in the seed.

## ADR-014: Field returns and PCR compliance computed in the domain

- **Status:** Accepted
- **Date:** 2026-11-30

### Context
Asset owners register when a recovered component comes back from the field and need to know whether it reached its PCR target, which supplier performs better and which spray session coated a prematurely failed component (US39–US43).

### Decision
- `FieldReturn` is an aggregate of Traceability created from the component and its latest `DELIVERED` recuperation: service life = hourmeter at return − hourmeter at entry; outcome `ACHIEVED`, `PREMATURE_FAILURE` or `NOT_EVALUABLE` (no PCR target); the origin spray sessions are copied from the recuperation.
- A premature failure raises `PrematureFailureDetectedEvent`; Notifications alerts the supplier's quality engineers and the asset owner's reliability engineers.
- The PCR compliance report lives in Reporting and reads `FieldReturnSnapshot`s through `ITraceabilityContextFacade`, grouping by supplier, machine model or component type.
- Asset owners see the components of every customer linked to them (`Customer.LinkedAssetOwnerOrganizationId`) and the certificates of those components.

### Consequences
- **Positive:** the evaluation is deterministic and auditable; both segments share the same data without the asset owner reading the supplier's sessions.
- **Negative:** the link between an asset owner organization and a supplier's customer is set by the supplier.

## ADR-015: Controller tag mapping proposed by keyword heuristics

- **Status:** Accepted
- **Date:** 2026-11-30

### Context
The tag file of a PLC names hundreds of addresses; mapping each one to a subsystem and a process parameter by hand is slow and error-prone (US10, US11).

### Decision
- `ControllerTag` is an entity of the `Controller` inside the `HvofSystem` aggregate. The import (rows parsed by the client from CSV or JSON) proposes a role, a subsystem type and a parameter from keywords in the tag name (`FDR`/`FEEDER` → powder feeder, `O2`/`OXY` → oxygen flow, `ALARM`/`FAULT` → fault indicator, ...).
- The maintenance supervisor confirms or corrects each mapping (`PUT .../tag-mappings/{tagId}`); the aggregate enforces one confirmed tag per parameter and that the subsystem measures the parameter.

### Consequences
- **Positive:** most tags arrive already classified; the invariants stay in the aggregate.
- **Negative:** the heuristics are English/Spanish keyword based and must be reviewed for other vendors' naming conventions.
