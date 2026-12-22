<div align="center">

# Jellyfin Remote Auth Plugin

**Trusted-header SSO for Jellyfin 12: forward auth with Authentik, Authelia, Traefik or Caddy.**<br>
Your reverse proxy signs users in; the plugin creates them in Jellyfin and grants libraries by group.

[![CI](https://github.com/BlackDark/jellyfin-plugin-remoteauth/actions/workflows/build.yml/badge.svg)](https://github.com/BlackDark/jellyfin-plugin-remoteauth/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/BlackDark/jellyfin-plugin-remoteauth)](https://github.com/BlackDark/jellyfin-plugin-remoteauth/releases/latest)
[![License](https://img.shields.io/github/license/BlackDark/jellyfin-plugin-remoteauth)](LICENSE)

[Docs](docs/README.md) · [Install](docs/install.md) · [Troubleshooting](docs/faq.md)

</div>

## Why

A proxy that already authenticates your users still leaves them facing a second Jellyfin login, with library access managed by hand.

- **One sign-in**: the identity headers from your proxy open a Jellyfin session.
- **Access by group**: map IdP groups to libraries and admin rights.
- **Apps keep working**: optional password login and Quick Connect for clients that can't use the proxy.
- **Guarded endpoints**: every SSO request needs a shared secret.

It needs a working reverse proxy and identity provider; it does not replace them.

## Install

In Jellyfin, open **Admin Dashboard → Plugins → Repositories** and add:

```
https://raw.githubusercontent.com/BlackDark/jellyfin-plugin-remoteauth/main/manifest.json
```

Install **Remote Auth** from the catalog, restart Jellyfin, then follow [the setup steps](docs/install.md#set-up).

> [!IMPORTANT]
> Only your reverse proxy may reach the SSO endpoints. The secret alone is not enough: see [docs/security.md](docs/security.md).

## Features

### Sign-in

- **Forward auth** through [Authentik, Authelia, Traefik, Caddy or Kubernetes Ingress](docs/proxy.md).
- **Auto-create users** on first login.
- **SSO button** on the [login page](docs/branding.md).

### Access control

- **Role mappings** from groups to libraries; [multiple matches merge](docs/rbac.md).
- **Admin group** for administrators.
- **Deny by default** for users who match no role.

All settings: [docs/configuration.md](docs/configuration.md).

## More

- [Troubleshooting](docs/faq.md)
- [Migrating existing users](docs/migration.md)
- [Contributing](CONTRIBUTING.md): `mise run check`. Issues and PRs are welcome.

---

<p align="center">
<a href="https://github.com/BlackDark/jellyfin-plugin-remoteauth/issues/new">Report a bug</a> · License: <a href="LICENSE">GPL-3.0</a> (required by linking against Jellyfin's GPLv3 libraries)<br>
<sub>This plugin is not affiliated with the Jellyfin project.</sub>
</p>
