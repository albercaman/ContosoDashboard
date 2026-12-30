# Phase 0 Research

## Decision: Preserve the existing application architecture

- **Decision:** Keep the feature in the existing Blazor Server, Razor Pages, EF Core, SQL Server LocalDB, Bootstrap 5.3, and service-layer architecture.
- **Rationale:** The feature specification is for the existing ContosoDashboard and the constitution requires separation of concerns and offline local execution.
- **Alternatives considered:** New standalone API or SPA; rejected because it would duplicate authentication and data access and add unneeded deployment complexity.

## Decision: .NET 11 framework baseline

- **Decision:** Treat .NET 11 (`net11.0`) and ASP.NET Core 11 as the repository baseline, matching the user's decision to keep the existing project target and align the documentation. Retain the existing Entity Framework Core 8 package references for now; validate their compatibility with .NET 11 during implementation rather than upgrading dependencies as part of this feature.
- **Rationale:** The application project already targets `net11.0` and references ASP.NET Core OpenID Connect 11.0.1. The constitution and README have been aligned with that target. Framework and package compatibility still requires build/test verification.
- **Alternatives considered:** Downgrade the application to .NET 8; rejected because the user chose to continue with .NET 11. Upgrade Entity Framework Core as part of this documentation change; rejected because it would expand scope and needs a separate compatibility review.

## Decision: Team representation

- **Decision:** Add minimal `Team` and `TeamMember` entities for explicit named-team sharing. Named team membership will be resolved from `TeamMember.UserId`; existing project membership remains in `ProjectMember`.
- **Rationale:** The specification requires sharing with named teams, but the current codebase has roles and project memberships but no team aggregate.
- **Alternatives considered:** Using departments or a user's role as a team; rejected because department and role do not represent a selectable, persistent named share recipient.

## Decision: Local file storage

- **Decision:** Store file bodies under a configuration-controlled local directory, use GUID-based relative paths, and store metadata, original name, content type, size, status, and stored path in EF Core.
- **Rationale:** GUID paths prevent filename collisions and cross-document overwrite. Database metadata remains queryable while file bodies stay outside SQL Server.
- **Alternatives considered:** Storing BLOB bytes in the database; rejected for the 25 MB per-file limit and future local-to-cloud migration because it couples file access to database storage. Using user-supplied names as paths; rejected because it can collide or expose paths.

## Decision: Fail-closed malware scanning

- **Decision:** Introduce an `IFileScanner` abstraction. The local implementation will execute or call the configured local scanner, require a clean result, and classify unavailable, timed-out, or inconclusive scans as rejected. Until a usable scanner is configured, the fail-closed implementation will reject uploads with a clear “scanner unavailable” result rather than make files accessible.
- **Rationale:** The feature specification requires that unscannable files fail closed, and the constitution requires offline/local infrastructure abstractions.
- **Alternatives considered:** Trusting MIME types or extensions only; rejected because they cannot satisfy malware or unscannable-file requirements. Installing a cloud antivirus service; rejected because the feature must remain offline.

## Decision: Authorization is checked in every operation

- **Decision:** Centralize document access in `IDocumentService` authorization methods and re-check them for list, search, preview, download, edit, replace, delete, and share operations. Access is granted only through administrator role, uploader ownership, project membership or project-manager ownership, or an active `DocumentShare`.
- **Rationale:** Route attributes alone cannot enforce object-level access, and this directly addresses unauthorized list, preview, download, and guessed-ID access.
- **Alternatives considered:** Authorization only in Razor pages or route handlers; rejected because IDOR checks would be easy to bypass from other service entry points.

## Decision: Preview and download delivery

- **Decision:** Add authenticated, document-ID-based HTTP endpoints for preview and download. Only PDF and image content types return an inline preview; all supported types remain available through download. Both endpoints verify authorization immediately before returning the file and set no-cache and safe content-disposition headers.
- **Rationale:** Controlled endpoints provide a direct delivery boundary and allow service-level authorization. Previewing office documents in-browser is not guaranteed and is excluded by the specification.
- **Alternatives considered:** Embedding raw storage paths or static files; rejected because this would bypass authorization and leak file locations.

## Decision: Search and list implementation

- **Decision:** Build authorized EF Core queries that join document metadata with ownership, project membership, project manager, user share, and team share relationships before applying title, description, tag, uploader, project, category, date, and sorting filters. Project only the UI fields needed for list results.
- **Rationale:** Filtering authorization before search predicates prevents unauthorized metadata disclosure and avoids loading file bodies. Explicit indexes and projections support the 500-document and 2-second targets.
- **Alternatives considered:** Loading all documents and filtering in memory; rejected because it increases disclosure risk and memory/latency.

## Decision: Notifications and activity

- **Decision:** Extend the existing `NotificationType` for document share and project-document events and reuse `NotificationService`. Add `DocumentActivity` records for upload, download, replace, delete, and share events. Notification delivery remains in-app only.
- **Rationale:** Reusing existing notifications preserves the established architecture. Activity records are the audit source for administrator reports.
- **Alternatives considered:** A separate notification system or external queue; rejected as unnecessary complexity for the offline training scope.

## Decision: Testing

- **Decision:** Add focused unit and integration coverage for authorization matrices, file validation, storage replacement/deletion, search/list filtering, and preview/download authorization. The project has no existing test project, so a minimal test project should be added only in implementation tasks.
- **Rationale:** Constitution V requires smallest appropriate automated verification, especially for IDOR and role/ownership behavior.
- **Alternatives considered:** Manual browser checks only; rejected because security-sensitive authorization needs deterministic coverage.
