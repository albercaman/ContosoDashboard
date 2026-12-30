# Implementation Plan: Document Upload and Management

**Branch**: `001-document-upload-management` | **Date**: 2026-12-30 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-document-upload-management/spec.md`

## Summary

Add document upload, metadata management, controlled local file storage, search/list views, previews/downloads, sharing, notifications, activity records, and administrator reporting to ContosoDashboard. The implementation will extend the existing Blazor Server/EF Core/service architecture and enforce authorization on every document operation.

## Technical Context

**Language/Version**: C#; repository currently targets .NET 11, with constitution/README requiring ASP.NET Core 8.0  
**Primary Dependencies**: ASP.NET Core, Blazor Server, Razor Pages, Entity Framework Core 8, SQL Server LocalDB, Bootstrap 5.3  
**Storage**: SQL Server LocalDB for document metadata/activity/shares; local filesystem for file bodies  
**Testing**: No test project currently exists; add focused unit/integration tests for authorization and file operations  
**Target Platform**: Windows local training environment with LocalDB and local filesystem  
**Project Type**: Server-rendered Blazor/Razor web application  
**Performance Goals**: 25 MB upload in 30 seconds; 500-document list in 2 seconds; search in 2 seconds; preview in 3 seconds  
**Constraints**: Offline-only; fail closed for unavailable/inconclusive malware scan; no external identity or cloud storage  
**Scale/Scope**: Training-scale users and 500-document list/search scenarios

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-design gate

- **Offline/local execution:** PASS. SQL Server LocalDB and local filesystem are the selected storage implementations.
- **Authorization/data isolation:** PASS if all service and HTTP delivery operations perform current-user object authorization.
- **Separation of concerns:** PASS. Models, EF Core data access, document/storage/scanner abstractions, services, and Blazor/Razor UI remain separate.
- **Testability/observability:** PASS with targeted authorization and file-operation tests plus structured failure logging.
- **Training/safety boundaries:** PASS with explicit mock-security and scanner-availability limitations retained.
- **Technology baseline:** CONDITIONAL repository drift. The constitution and README specify ASP.NET Core 8.0, but the active project file targets `net11.0`. The feature plan will not broaden scope into framework migration; maintainers must reconcile this drift before implementation.

No feature-specific unresolved clarification remains. Named-team sharing requires minimal `Team` and `TeamMember` entities because the current codebase has no team aggregate.

## Project Structure

### Documentation (this feature)

```text
specs/001-document-upload-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── document-service-contract.md
│   └── http-delivery-contract.md
└── tasks.md             # Phase 2 output; not created by /speckit.plan
```

### Source Code (repository root)

```text
ContosoDashboard/
├── Models/
│   ├── Document.cs
│   ├── DocumentTag.cs
│   ├── DocumentShare.cs
│   ├── DocumentActivity.cs
│   ├── Team.cs
│   └── TeamMember.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Services/
│   ├── IDocumentService.cs
│   ├── DocumentService.cs
│   ├── IFileStorageService.cs
│   ├── LocalFileStorageService.cs
│   ├── IFileScanner.cs
│   └── LocalFileScanner.cs
├── Pages/
│   └── Documents.razor and focused task/dashboard integrations
└── wwwroot/
```

**Structure Decision**: Extend the existing web application rather than introducing a second project or microservice. Add a document service and storage/scanner interfaces, EF entities, controlled HTTP delivery endpoints, and focused Blazor/Razor views.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|---|---|---|
| Existing project targets .NET 11 while constitution requires ASP.NET Core 8.0 | Repository is already configured this way; this feature does not justify a framework-wide migration | Silently rewriting framework/package targets would be a separate, high-impact change |

## Post-design constitution re-check

- **Offline/local execution:** PASS.
- **Authorization/data isolation:** PASS in design; implementation must prove direct-object and mutation authorization with integration tests.
- **Separation of concerns:** PASS.
- **Testable changes/observability:** PASS in design; add focused test project and structured diagnostics.
- **Training/safety:** PASS.
- **Technology baseline:** CONDITIONAL until maintainers reconcile the project target with the constitution. No feature implementation should add external cloud or identity dependencies.
