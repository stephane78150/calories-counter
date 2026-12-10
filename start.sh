#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

echo "Close this terminal or press Ctrl+C to stop the application."

cd "$repo_root/client-react"
pnpm install --frozen-lockfile
pnpm build

cd "$repo_root"
dotnet run --project "$repo_root/api-dotnet/CaloriesCounter" --launch-profile http
