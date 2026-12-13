# ADR-002: Identity persistence and OpenID Connect server

- Status: accepted
- Date: 2026-12-12

## Context

`TourCoreIdentity` currently authenticates one user stored in configuration and signs
JWT access tokens with one symmetric secret. It has no authoritative user store,
refresh-token lifecycle, revocation, key rotation or security-event persistence. This
is suitable only for local development and cannot become the production identity
boundary through incremental additions to the custom token issuer.

## Decision

1. Identity owns a separate logical PostgreSQL database named `TourCoreIdentityDb`.
   It may run on the same PostgreSQL server/cluster as other TravelCore databases,
   but uses its own connection string, database user and migrations.
2. ASP.NET Core Identity owns users, password hashes, roles, lockout and security
   stamps. Other contexts reference users only by stable subject ID or token claims.
3. OpenIddict is the OAuth 2.0/OpenID Connect implementation and owns applications,
   authorizations, scopes and tokens. TravelCore does not implement token protocols
   or refresh-token storage itself.
4. Browser clients target Authorization Code with PKCE. Service clients use Client
   Credentials. Refresh tokens use rotation/revocation through OpenIddict persistence.
5. The existing Resource Owner Password endpoint is a compatibility mechanism only.
   It is disabled by default outside Development and removed after UI migration.
6. Production signing credentials come from external secret/certificate storage.
   Development certificates or secrets are never accepted as production defaults.
7. Identity migrations run explicitly and are not applied implicitly by the API.
8. Login failures, lockouts, token issuance and revocation produce structured audit
   events without passwords, token values or other secrets.

## Consequences

- Identity can be deployed and backed up independently without another PostgreSQL
  server or container.
- Database creation and a dedicated database credential become deployment steps.
- Existing clients require a staged migration to standards-based flows.
- The current configuration user and custom JWT issuer are removed after the database
  bootstrap and compatibility transition are complete.
