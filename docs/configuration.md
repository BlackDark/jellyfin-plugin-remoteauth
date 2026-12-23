# Configuration

**Admin Dashboard → Plugins → Remote Auth**

## General tab

| Field | Default | Description |
|-------|---------|-------------|
| Enable Remote Auth | true | Master on/off (`Enabled` in XML). Off → `503` on SSO endpoints |
| Secret Header Name | `X-Remote-Auth-Secret` | Shared secret header name |
| Secret Header Value | *(empty)* | Shared secret; blank refuses all requests (`503`) |
| Username Header | `X-Remote-Auth-User` | Required; must match the Jellyfin username (case-insensitive, as in Jellyfin) |
| Email Header | `X-Remote-Auth-Email` | Unused; kept for proxy compat |
| Display Name Header | `X-Remote-Auth-Name` | Not written to the Jellyfin user; kept for proxy compat |
| Groups Header | `X-Remote-Auth-Groups` | Pipe-delimited IdP groups |
| Groups Delimiter | `\|` | Delimiter in the groups header |
| Admin Group | *(empty)* | Members always get admin + all libraries |
| Auto-create Users | true | Create Jellyfin accounts on first login |
| Allow password login | true | Hybrid: keep `AuthenticateByName` (Infuse). Off = Remote Auth-only after SSO |
| Default Role | *(empty)* | Fallback Role Mapping name; **blank = deny (`403`)** |

## Role Mappings tab

Map IdP group names to Jellyfin permissions. Group/role matching is case-insensitive. Multiple matches merge with union semantics (most permissive wins). **Priority** only sorts merge order.

Minimal example: Role / Group Name `jellyfin-users`, All Libraries on.

Manual user-editor permission edits are overwritten on the next successful SSO. More detail: [docs/rbac.md](rbac.md), [docs/migration.md](migration.md).

XML paths, backup, and GitOps example: [docs/config-file.md](config-file.md).

## Apps: password and Quick Connect

| Client | How to sign in |
|--------|----------------|
| Browser (proxy SSO) | `GET /sso/RemoteAuth/Login` with headers + RBAC match |
| Infuse / username+password apps | **Allow password login** on (default). Set a known Jellyfin password. New auto-created users get a random unknown password until you set one. |
| Official apps with Quick Connect | Optional when hybrid password is on. See steps below. |

**Allow password login** (default **on**): hybrid SSO + local password. Password login bypasses IdP MFA. Turn **off** for Remote Auth-only accounts.

### Quick Connect

When password login is off, or for clients that support it:

1. Enable Quick Connect in Jellyfin (**Dashboard → General → Quick Connect**).
2. Protect `/sso/RemoteAuth/QuickConnect` and `POST .../Authorize` like Login (secret + identity headers).
3. Open `/sso/RemoteAuth/QuickConnect` in a browser behind the proxy.
4. Enter the code from the app. Username in headers must match the QC session. After 5 bad codes the session is invalidated.

Infuse does not support Quick Connect. Use hybrid password login. Unmatched users still get **403**.

## How it works

```
Browser          Reverse Proxy           Jellyfin Plugin
   |                   |                       |
   |-- request ------->|                       |
   |                   |-- forward auth check ->| IdP
   |                   |<-- 200 + headers ------|
   |                   |                       |
   |-- GET /sso/RemoteAuth/Login -------------->|
   |   (proxy injects identity + secret headers)|
   |                   |                       |
   |<-- HTML (stores token, redirects to /) ----|
   |-- authenticated -->                       |
```

1. User opens Jellyfin (branding SSO button or redirect to Login).
2. Reverse proxy authenticates via the IdP and attaches identity headers.
3. Browser `GET /sso/RemoteAuth/Login` reaches Jellyfin with secret + identity headers.
4. Plugin validates the secret, syncs the user, applies RBAC, returns HTML that stores the session token and redirects home.
