<!--
Sync Impact Report
- Version change: 1.0.0 -> 1.1.0
- Modified sections: Training and Technology Constraints (ASP.NET Core 8.0
  baseline updated to ASP.NET Core 11.0 to match the maintained application target)
- Added sections: none
- Removed sections: none
- Follow-up: Validate the existing Entity Framework Core 8 packages against .NET 11
  separately; this documentation amendment does not upgrade dependencies.
-->
# ContosoDashboard Constitution

## Core Principles

### I. Training Purpose and Explicit Safety Boundaries

The application MUST remain a self-contained training system, not a production
design or deployment target. Features, examples, documentation, and seed data
MUST clearly distinguish educational behavior from production-ready behavior.
Mock authentication and known training limitations MUST remain visible and MUST
NOT be presented as secure production alternatives. These boundaries prevent
learners from copying intentionally simplified patterns into real systems.

### II. Offline-First and Local Execution

The implementation MUST run locally without external cloud services or network
subscriptions. SQL Server LocalDB, local file storage, and mock identity data
MUST be the default development path. Infrastructure dependencies SHOULD be
behind interfaces so local implementations can later be replaced by Azure or
other providers without changing application behavior. This preserves the
repository's offline training experience and demonstrates migration-ready
separation of concerns.

### III. Authorization and Data Isolation by Default

Every protected page and service operation MUST enforce authentication and
authorization. Access decisions MUST use the authenticated user's role and
ownership or membership context; callers MUST NOT infer authorization solely
from a route, identifier, or user-visible state. Razor authorization attributes,
claims-based policies, service-level checks, and secure redirects MUST work
together to prevent unauthorized access and insecure direct object references.
The intentional mock authentication implementation MUST never imply that
password or identity-provider controls are complete.

### IV. Separation of Concerns and .NET Best Practices

The solution MUST preserve clear boundaries among Razor and Blazor pages,
models, EF Core data access, and application services. New behavior MUST use
dependency injection and async operations where I/O is involved. Entity
relationships, seed data, and indexes MUST be kept consistent with the existing
domain model. Reusable infrastructure MUST be abstracted when it enables
testability or local-to-cloud substitution, but unnecessary complexity MUST NOT
be introduced for hypothetical requirements.

### V. Testable Changes and Observability

Behavioral changes MUST include the smallest appropriate automated verification,
and security-sensitive changes MUST include authorization and data-isolation
coverage. Tests MUST be deterministic and runnable in the documented local
environment. Pages and services SHOULD emit structured, actionable diagnostics
for failures without logging credentials, tokens, or personal data. Verification
of authentication redirects, role permissions, member-only resources, database
behavior, and key rendering paths is required for changes affecting those areas.

## Training and Technology Constraints

- The primary stack MUST remain ASP.NET Core 11.0, Blazor Server, Razor Pages,
  Bootstrap 5.3, Entity Framework Core, and SQL Server LocalDB.
- Features MUST remain compatible with the repository's offline, local
  development workflow and seeded training users.
- Production-only dependencies, secrets, credentials, and real identity
  providers MUST NOT be added merely to demonstrate a feature.
- User-facing changes MUST preserve accessible Bootstrap styling and clear
  authentication or authorization states.
- Data access MUST respect EF Core relationships and avoid N+1 patterns by
  loading required entities explicitly or projecting only required fields.
- New configuration MUST use ASP.NET Core configuration patterns and MUST
  provide safe local defaults.
- Known mock-security limitations MUST be documented rather than silently
  treated as production controls.

## Development and Review Workflow

- Work SHOULD begin with a written, testable specification that identifies
  affected users, routes, models, services, and acceptance scenarios.
- Before implementation, maintainers MUST define or update the applicable
  design, task breakdown, and validation approach for non-trivial changes.
- Implementation MUST be limited to approved scope and preserve existing
  architecture boundaries and public behavior unless the specification calls
  for a change.
- Every change MUST pass the relevant build, automated tests, and focused manual
  checks before merge. Security-sensitive changes require explicit verification
  of login, logout, role access, and cross-user data isolation.
- Pull requests MUST explain the user-visible behavior, technical impact,
  migration or configuration requirements, test evidence, and any known
  limitations introduced or retained.
- Complexity MUST be justified against a concrete repository requirement;
  YAGNI, local simplicity, and offline operation take precedence over speculative
  extensibility.

## Governance

This Constitution supersedes undocumented project preferences and is the
minimum governance standard for changes to ContosoDashboard specifications,
plans, tasks, implementation, and reviews. Principles MAY be refined through a
documented amendment that states the rationale, compatibility impact, and
migration or rollout steps when applicable.

Amendments require a documented proposal, repository maintainer approval, and
an updated constitution version and amendment date. Semantic versioning MUST
be used: a MAJOR bump removes or redefines a core principle or governance rule,
a MINOR bump adds or materially expands a principle or section, and a PATCH
bump clarifies or refines wording without changing intent. Every pull request
and review MUST verify compliance with the current Constitution, and
non-trivial complexity or exceptions MUST be recorded in the relevant feature
plan.

**Version**: 1.1.0 | **Ratified**: 2026-12-29 | **Last Amended**: 2026-12-30
