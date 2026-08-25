#!/usr/bin/env bash
# Runs once, right after the container is created.
# Keep it idempotent and keep it fast -- this is the "clone and go" step.
set -euo pipefail

echo "==> Restoring NuGet packages"
dotnet restore src/KcdnugApi/KcdnugApi.csproj

echo "==> Trusting the local dev HTTPS certificate"
dotnet dev-certs https --trust 2>/dev/null || true

echo "==> Installing Claude Code into the container"
# The agent lives in the sandbox, not on your laptop. It can only reach
# what this container can reach.
npm install -g @anthropic-ai/claude-code

echo ""
echo "  Ready. Try:"
echo "    dotnet run --project src/KcdnugApi     # then hit http://localhost:5080/whoami"
echo "    claude                                 # the agent, boxed in here with you"
echo ""
