# Changelog

All notable changes to the EdgeWatch Platform are documented in this file. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project adheres to [Semantic Versioning](https://semver.org/).

## [2.0.0] - 2026-11-30
### Added
- **Billing** bounded context: plans seeded on startup, `GET /plans`, `GET /plans/{id}`, `POST /subscriptions` (plan compatible with the organization type, one-year subscription, previous one cancelled), `GET /subscriptions`, `GET /subscriptions/{id}`.
- **Notifications** bounded context: alerts raised from deviations (`PARAMETER_DEVIATION`), fault cases (`CRITICAL_FAULT`), recurring patterns (`RECURRING_PATTERN`) and premature failures (`PREMATURE_FAILURE`), addressed to a role; `GET /alerts?status=&severity=`, `GET /alerts/{id}`, `PATCH /alerts/{id}/attention`; notification preferences per user (`GET`/`PUT /notification-preferences`); e-mail channel through Mailchimp Transactional and newsletter audience through the Mailchimp Marketing API (`POST /newsletter/subscriptions`, anonymous).
- Equipment: `PATCH /hvof-systems/{id}/status` (refused while a session is active) and controller tags (`POST .../controllers/{id}/tag-imports` with proposed mapping, `GET .../tags`, `PUT .../tag-mappings/{tagId}`).
- Traceability: field returns (`POST`/`GET /components/{id}/field-returns`) with service life and PCR outcome, `GET /components/{id}/history`, consolidated `GET /components` for asset owners with supplier and customer data.
- Fault Diagnosis: recurring patterns (`recurring`, `occurrencesInPeriod`, `recurrencePeriodDays`; `FaultDiagnosis:RecurrenceThreshold` / `RecurrencePeriodDays`), filters `hvofSystemId`, `parameter` and `recurring` on `GET /fault-cases`, and `GET /fault-cases/frequency?from=&to=`.
- Process Monitoring: `GET /hvof-systems/{id}/spray-sessions?from=&to=`; a session cannot start on a system that is not `ACTIVE`.
- Reporting: `POST /recuperations/{id}/quality-certificate`, `GET /components/{id}/quality-certificates` and `GET /reports/pcr-compliance?groupBy=&from=&to=`.
- Context facades `IProcessMonitoringContextFacade` and `IBillingContextFacade`; `IIamContextFacade` resolves users by role and organization names; `ITraceabilityContextFacade` exposes recuperation and field return snapshots.
- ADR-012 … ADR-015.

### Changed
- `GET /components` is scoped to the signed-in organization (it listed every component) and `GET /components/{id}` hides components of other organizations.
- `ComponentResource` gains `supplierOrganizationId`, `customerLegalName` and `customerRuc`; `FaultCaseResource` gains the recurrence fields.
- The domain event interceptor dispatches the events raised by handlers within the same unit of work (fault cases opened from readings now reach their handlers).
- Migration `AddBillingNotificationsFieldReturnsAndControllerTags` (tables `plans`, `subscriptions`, `alerts`, `notification_preferences`, `newsletter_subscriptions`, `field_returns`, `field_return_origin_sessions`, `controller_tags`; new columns in `fault_cases`).

## [1.1.0] - 2026-11-28
### Added
- Nested resources `GET /hvof-systems/{id}/recipes`, `GET /customers/{id}/components`, `GET /customers/{id}/recuperations` and `GET /recuperations/{id}/spray-sessions`; a missing parent answers `404`.
- `global.json` pinning the .NET 10 SDK and `.dockerignore`.
- `CONTRIBUTING.md`, `LICENSE.md` (MIT) and `docs/adrs.md` (ADR-001 … ADR-011).

### Changed
- `GET /users`, `GET /hvof-systems`, `GET /customers`, `GET /recuperations` and `GET /spray-sessions` list the signed-in user's organization and no longer take `organizationId`, `supplierOrganizationId`, `customerId` or `recuperationId` query parameters (ADR-011).
- Dockerfile simplified to a publish stage and an `aspnet:10.0` runtime stage listening on port 8080.

### Removed
- `GET /recipes?hvofSystemId=` (replaced by the nested resource).

## [1.0.1] - 2026-11-11
### Added
- `.gitattributes` normalizing line endings to LF.

## [1.0.0] - 2026-11-11
### Added
- Shared kernel: `AggregateRoot` with domain events dispatched through Cortex.Mediator, `Result<T>` and `Error`, RFC 9457 problem details localized in English and Spanish, global exception handler, auditing interceptor and command pipeline behaviors.
- IAM: organizations, users with roles, sign-up (organization + administrator), sign-in with JWT, role assignment and custom authorization middleware; roles seeded on startup.
- Equipment: HVOF systems with subsystems, parameters, parts and controllers; recipes with threshold bands, applicabilities and DRAFT → ACTIVE → RETIRED lifecycle; update endpoints.
- Traceability: customers, recovered components and recuperation orders linked to spray sessions.
- Process Monitoring: spray sessions with frozen recipe bands, reading ingestion classified by band, deviations summary, complete and abort.
- Fault Diagnosis: cause-effect rules seeded per organization and fault cases opened from out-of-band readings, with acknowledge and resolve.
- Reporting: customizable report templates (branding, page setup, sections of widgets) seeded per organization and the registry of generated reports.
- OpenAPI documentation with Scalar, Dockerfile and README.

### Fixed
- Recuperation `DateOnly` columns are converted explicitly for the MySQL provider.
