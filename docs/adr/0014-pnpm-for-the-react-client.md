# Use pnpm for the React client

The React client in `client-react/` uses pnpm to install dependencies and run scripts. Its `pnpm-lock.yaml` is committed to make installs reproducible, and the `packageManager` field pins the pnpm version. npm's lockfile is not maintained.

## Consequences

- Developers need Node.js and pnpm to work on or build the React client.
- `start.cmd`, the README, and the client ADRs use pnpm commands.
- pnpm's local store and other tool caches are ignored by git.
