# Document Service Contract

This contract defines internal service behavior for the Blazor Server feature. It is not an external REST API.

## Document Upload

**Operation:** `UploadAsync`

**Input:** current user ID, one or more file streams with original names and content types, title, category, optional description/project/task, and tags.

**Output:** one result per file with document ID or a rejection reason.

**Rules:**

- Require authentication and an Employee-or-higher role.
- Allow project association only when the current user is a project member or project manager, except administrators may use any project.
- Validate size, extension, content type, title, category, task-project consistency, and local scan.
- Create no available document metadata for a rejected file.
- Use a GUID storage name and return per-file progress and success/failure state.

## Document Query

**Operations:** `GetMyDocumentsAsync`, `GetProjectDocumentsAsync`, `GetSharedDocumentsAsync`, `SearchAsync`

**Rules:**

- Re-evaluate authorization before returning metadata.
- Apply title, upload date, category, project, size, and uploader sorting as requested.
- Search title, description, tags, uploader display name, and project name.
- Return only authorized records.

## Preview and Download

**Operations:** `PreviewAsync(DocumentId)`, `DownloadAsync(DocumentId)`

**Rules:**

- Return not-found without metadata for unauthorized or unknown IDs.
- Preview succeeds only for authorized PDF and image content.
- Download succeeds for every authorized supported content type.
- Resolve a mutable share/project membership at request time rather than trusting cached UI state.

## Edit and Replace

**Operations:** `UpdateMetadataAsync`, `ReplaceFileAsync`

**Rules:**

- Owner or administrator may edit metadata or replace the file.
- Replacement validates and scans the new file before making it available.
- Preserve document metadata and identity across a valid replacement.
- If replacement storage fails, leave the prior file available.

## Delete

**Operation:** `DeleteAsync`

**Rules:**

- Confirm ownership, project-manager, or administrator permission.
- Require explicit UI confirmation.
- Permanently remove both file body and normal document metadata or make deletion state non-retrievable.

## Sharing

**Operations:** `ShareWithUserAsync`, `ShareWithTeamAsync`, `RevokeShareAsync`

**Rules:**

- Owner or administrator may manage sharing.
- Create an in-app notification for each newly selected recipient.
- Update authorized visibility immediately and revoke access without a client-side refresh assumption.

## Activity and Reports

**Operations:** `RecordActivityAsync`, `GetAdminReportAsync`

**Rules:**

- Record upload, download, replace, delete, and share actions.
- Administrator-only report generation includes document types, active uploaders, and access patterns.
