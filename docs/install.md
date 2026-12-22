# Install and set up

Prerequisite: a working reverse proxy and identity provider (IdP). This plugin does not replace the IdP.

## Plugin catalog (recommended)

1. In Jellyfin: **Admin Dashboard → Plugins → Repositories**
2. Add a repository:
   - **Name:** `Remote Auth`
   - **URL:** `https://raw.githubusercontent.com/BlackDark/jellyfin-plugin-remoteauth/main/manifest.json`
3. **Catalog** → Authentication → install **Remote Auth**
4. Restart Jellyfin

## Set up

1. **Install** the plugin ([Catalog](#plugin-catalog-recommended)), then restart Jellyfin.
2. Open **Admin Dashboard → Plugins → Remote Auth**.
3. Set **Secret Header Value** to the output of a long random generator (example: `openssl rand -hex 32`). Leave header names at defaults unless your proxy needs different names.
4. On the **Role Mappings** tab, add at least one mapping whose **Role / Group Name** matches an IdP group as it appears in the groups header (matching is case-insensitive; example `jellyfin-users`). Enable the libraries that group should see.
5. Leave **Default Role** blank to deny unmatched users (`403`), or set it to a Role Mapping name for a fallback.
6. Wire the reverse proxy ([default: Authentik + Traefik](proxy.md#authentik-and-traefik-default)): authenticate, inject username/groups headers, inject the **same** secret as step 3, and [isolate SSO endpoints](security.md).
7. Send the browser to **`/sso/RemoteAuth/Login`**. Headers on ordinary Jellyfin pages are not enough. Easiest path: [branding SSO button](branding.md) (**Dashboard → Branding**).
8. **Verify:** SSO button (or `/sso/RemoteAuth/Login` behind the proxy) → Jellyfin home while logged in. Failures → [Troubleshooting](faq.md).

Other proxies (Caddy, Authelia, Kubernetes Ingress): [docs/proxy.md](proxy.md).

Existing users / permission overwrite / disabled-user behavior: [docs/migration.md](migration.md).

## From GitHub release

1. Download the latest `.zip` from [Releases](https://github.com/BlackDark/jellyfin-plugin-remoteauth/releases)
2. Extract into the Jellyfin plugins directory:

   ```bash
   # Linux
   unzip remote-auth_*.zip -d /var/lib/jellyfin/plugins/RemoteAuth/

   # Docker
   unzip remote-auth_*.zip -d /config/plugins/RemoteAuth/
   ```

3. Restart Jellyfin

## From source

Requires .NET 10 SDK **or** Docker (Jellyfin 12):

```bash
make build          # or: make docker-build
sudo cp dist/*.dll dist/meta.json /var/lib/jellyfin/plugins/RemoteAuth/
sudo systemctl restart jellyfin
```

`make package` builds an installable zip.
