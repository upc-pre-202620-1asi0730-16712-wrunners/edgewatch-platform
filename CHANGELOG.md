# Changelog

All notable changes to the EdgeWatch Platform are documented in this file. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project adheres to [Semantic Versioning](https://semver.org/).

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
