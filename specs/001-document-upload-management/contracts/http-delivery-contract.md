# HTTP Preview and Download Contract

will expose authenticated document-ID endpoints instead of static file URLs.

## Preview

- **Route:** `GET /documents/{documentId}/preview`
- **Authorization:** Authenticated user with current document access
- **Response:**
  - `200`: PDF or image content inline
  - `403` or indistinguishable not-found: unauthorized access
  - `404`: unknown or deleted document
  - `415`: content type does not support browser preview
- **Headers:** `Content-Type`, `Content-Length`, `X-Content-Type-Options: nosniff`, `Cache-Control: no-store`
- **Storage:** Resolved through `IDocumentService` and `IFileStorageService`, never from a client-supplied path

## Download

- **Route:** `GET /documents/{documentId}/download`
- **Authorization:** Authenticated user with current document access
- **Response:**
  - `200`: supported document attachment
  - `403` or indistinguishable not-found: unauthorized access
  - `404`: unknown or deleted document
- **Headers:** `Content-Type`, `Content-Disposition: attachment`, `Content-Length`, `X-Content-Type-Options: nosniff`, `Cache-Control: no-store`

The preview and download routes must re-run authorization, record successful preview/download activity, and remain effective when membership or share state changes.
