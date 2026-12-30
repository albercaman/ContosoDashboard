# Data Model

## Document

Stores document metadata and a reference to local file storage. The file body is not stored in SQL Server.

| Field | Type | Rules |
|---|---|---|
| DocumentId | int, key | Generated |
| Title | string(1-255) | Required |
| Description | string(0-2000) | Optional |
| Category | enum | One of ProjectDocuments, TeamResources, PersonalFiles, Reports, Presentations, Other |
| UploaderId | int, foreign key | Required; immutable after upload |
| ProjectId | int?, foreign key | Optional |
| TaskId | int?, foreign key | Optional; when set, project must match the task project |
| StoredRelativePath | string(1-1024) | Required; GUID-based relative path |
| OriginalFileName | string(1-255) | Required; display metadata only |
| ContentType | string(1-255) | Required; allow-list based |
| FileExtension | string(1-10) | Required |
| FileSizeBytes | long | 1 through 26,214,400 bytes |
| Status | enum | PendingScan, Available, Rejected, Deleted |
| UploadedAt | DateTime | UTC |
| UpdatedAt | DateTime | UTC |

Relationships:

- Document belongs to one uploader (`User`) and optionally one project and one task.
- Document has zero or more shares and activity records.
- Deleting a document transitions it to `Deleted` only after the file body is removed; `Deleted` metadata is not exposed by normal queries.

## DocumentTag

Normalizes user-defined tags for search and filtering.

| Field | Type | Rules |
|---|---|---|
| DocumentTagId | int, key | Generated |
| DocumentId | int, foreign key | Required |
| Tag | string(1-50) | Trimmed; duplicates per document rejected |

Indexes:

- Unique `(DocumentId, Tag)`
- Tag value index for search

## DocumentShare

Represents an explicit named-user or named-team share.

| Field | Type | Rules |
|---|---|---|
| DocumentShareId | int, key | Generated |
| DocumentId | int, foreign key | Required |
| RecipientUserId | int?, foreign key | Mutually exclusive with TeamId |
| TeamId | int?, foreign key | Mutually exclusive with RecipientUserId |
| GrantedByUserId | int, foreign key | Required |
| GrantedAt | DateTime | UTC |
| RevokedAt | DateTime? | Optional |

Rules:

- Exactly one recipient user or team must be set.
- Revoked shares do not grant access.
- Administrators and document owners may create or revoke shares.

## Team

A named group that can receive document shares.

| Field | Type | Rules |
|---|---|---|
| TeamId | int, key | Generated |
| Name | string(1-255) | Required and unique |
| Description | string(0-1000) | Optional |

## TeamMember

| Field | Type | Rules |
|---|---|---|
| TeamMemberId | int, key | Generated |
| TeamId | int, foreign key | Required |
| UserId | int, foreign key | Required |

Rules:

- Unique `(TeamId, UserId)`.

## DocumentActivity

Audit record for document operations and report generation.

| Field | Type | Rules |
|---|---|---|
| DocumentActivityId | int, key | Generated |
| DocumentId | int, foreign key | Required |
| UserId | int, foreign key | Required |
| ActivityType | enum | Upload, Download, Replace, Delete, Share, RevokeShare, Preview |
| OccurredAt | DateTime | UTC |
| ProjectId | int? | Snapshot for reporting |

Rules:

- Access-denied attempts are not recorded as document access unless a future audit requirement adds separate security-event logging.
- Activity does not contain file bodies or personal file contents.

## Existing Entities Used

- `User`: uploader, owner, recipient, administrator and role context.
- `Project`: project association and project-manager context.
- `ProjectMember`: project membership for project-document access.
- `TaskItem`: task/project association on upload.
- `Notification`: in-app share and project-document notifications.
