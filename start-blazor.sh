#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

echo "Press Ctrl+C to stop the API and the Blazor front."

# The Blazor front calls the API from its server: start the API first, and stop it with the front.
dotnet run --project "$repo_root/api-dotnet/CaloriesCounter" --launch-profile http &
api_pid=$!
trap 'kill "$api_pid" 2>/dev/null || true' EXIT

# Building the front also builds its stylesheet (it installs the Node dependencies in client-blazor/).
dotnet run --project "$repo_root/client-blazor/CaloriesCounter.Blazor" --launch-profile http
