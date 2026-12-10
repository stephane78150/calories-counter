# The dev container sandboxes Claude Code

Claude Code runs inside the development container, installed by the `ghcr.io/anthropics/devcontainer-features/claude-code` feature. The container is its sandbox: it reaches only the mounted repository and the SQL Server service, so it can run without permission prompts. Its configuration and login live in the `claude-config` Docker volume, through `CLAUDE_CONFIG_DIR`, and survive rebuilds. Telemetry and auto-updates are off.

Outbound network traffic is not restricted. The application is a hello world with no sensitive data, so a firewall script and the `NET_ADMIN` and `NET_RAW` capabilities it needs are not worth their upkeep.

## Consequences

- Claude Code can download packages and reach any site from the container.
- A rebuild of the container updates Claude Code; it does not update itself.
- Erasing the `claude-config` volume signs Claude Code out.
