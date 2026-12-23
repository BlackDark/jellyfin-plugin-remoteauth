# Troubleshooting

| Symptom | Likely cause |
|---------|----------------|
| `503` | Plugin disabled, or **Secret Header Value** blank |
| `401` | Wrong/missing secret, or missing username header |
| `403` | Groups header does not match Role Mapping / Default Role / Admin Group (check delimiter `|` vs `,`) |
| Login works for some users only | Username must match the Jellyfin username (letter case is ignored). See [docs/migration.md](migration.md) |
| Headers present but no session | Never hit `/sso/RemoteAuth/Login` ([branding](branding.md) or redirect) |
| Infuse fails after SSO | Set a known Jellyfin password; keep **Allow password login** on |
