# Document Upload Management Quickstart

## Prerequisites

- .NET 11 SDK.
- Windows with SQL Server LocalDB available.
- Repository dependencies restored.
- The active application database created or updated.
- Access to a configured local document scanner or use the test mode that rejects uploads when scanning is unavailable.
- Sample test users: Administrator, Project Manager, Team Lead, and Employee.

## Start the Application

```powershell
Set-Location <repo-root>\ContosoDashboard
dotnet run
```

Sign in through the mock login page using the seeded training users.

## Validate Upload

1. Sign in as Ni Kang.
2. Open the document upload view and select one PDF/image under 25 MB.
3. Enter a title and category, optionally select a project and task.
4. Submit and verify per-file progress, success, metadata, uploader, size, and content type.

**Expected:** The file appears in My Documents and is not stored under its user-provided filename.

## Validate Rejection

Test a file over 25 MB, an unsupported extension, and a file while the scanner is unavailable.

**Expected:** Each file receives a specific rejection; no rejected file becomes accessible or appears in document lists.

## Validate Authorization

1. Sign in as Ni Kang and create personal and project documents.
2. Sign in as another Employee who is not a project member and attempt direct preview/download by document ID.
3. Sign in as the Project Manager and Team Lead scopes and verify only the permissions described by the feature.
4. Sign in as the Administrator and verify cross-user audit access.

**Expected:** Unauthorized metadata, preview, download, edit, replacement, deletion, and sharing are denied.

## Validate Search and Views

1. Upload documents with categories, projects, descriptions, and tags.
2. Open My Documents and Shared with Me.
3. Sort and filter by title, upload date, category, project, and size.
4. Search by title, description, tag, uploader, and project.
5. Open PDF/image preview and download representative office/text files.

**Expected:** Lists complete within 2 seconds for up to 500 documents; searches complete within 2 seconds; preview loads within 3 seconds.

## Validate Maintenance and Sharing

1. As the owner, edit metadata and replace a file.
2. Share it with a named user and named team.
3. Verify recipients receive in-app notifications and can find the document in Shared with Me.
4. Revoke a share and confirm the recipient loses access.
5. Delete with confirmation as owner, project manager, or administrator as permitted.

**Expected:** Existing metadata remains associated after replacement; revoked access and canceled/failed operations leave no misleading accessible state.

## Validate Dashboard and Reports

1. Upload multiple documents and open the dashboard.
2. Verify the five most recent documents and document count.
3. Record upload, preview, download, replacement, share, and delete activity.
4. Sign in as Administrator and generate the document report.

**Expected:** Recent Documents and counts match authorized uploads; reports aggregate types, active uploaders, and access patterns.
