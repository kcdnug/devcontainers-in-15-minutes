# Dev Containers in 15 Minutes — KCDNUG

Demo repo for the lightning talk. The whole point: **clone this, reopen in
container, and you have a working .NET 9 environment plus a coding agent —
without installing .NET, Node, or the GitHub CLI on your laptop.**

## Try it

1. Install [Docker Desktop](https://www.docker.com/products/docker-desktop/) and the
   VS Code [Dev Containers extension](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).
2. Clone this repo, open it in VS Code.
3. Command Palette → **Dev Containers: Reopen in Container**.
4. Wait for the first build (a few minutes; it is cached after that).
5. In the container terminal:

   ```bash
   dotnet run --project src/KcdnugApi
   ```

6. Open <http://localhost:5080/whoami> on your host. Note the Linux hostname —
   your browser is on Windows, the code is not.

No VS Code? The CLI does the same thing:

```bash
npm install -g @devcontainers/cli
devcontainer up --workspace-folder .
devcontainer exec --workspace-folder . dotnet run --project src/KcdnugApi
```

## What's in here

| Path | Why it matters |
|---|---|
| `.devcontainer/devcontainer.json` | The entire environment, as reviewable config |
| `.devcontainer/post-create.sh` | One-time setup — restore, certs, install the agent |
| `.claude/settings.json` | The agent's rules of engagement, checked into the repo |
| `src/KcdnugApi/Program.cs` | `/whoami` proves which machine the code is on |

## The agent angle

The reason a dev container is interesting in 2026 isn't just onboarding. It's
that a container is a **blast radius**.

When you run a coding agent on your laptop, it can reach your whole laptop:
every repo, your SSH keys, your cloud credentials, your browser profile. Every
"are you sure?" prompt exists because the answer to "what can this touch?" is
"everything."

Move the agent inside the container and that question has a real answer:

- **Filesystem** — it sees the workspace folder. Not `~/.ssh`, not your other
  30 repos, not your Documents folder.
- **Credentials** — it gets the env vars you deliberately passed in. Scope a
  throwaway token to this project instead of mounting your whole `~/.aws`.
- **Blast radius** — worst case, you rebuild the container. That's a coffee
  break, not an incident.
- **Reproducibility** — the agent's environment is the same one that's in CI,
  so "it worked when the agent ran it" actually means something.

This is what makes letting the agent run more autonomously a *defensible*
engineering decision rather than a shrug. The sandbox is doing the work that
the confirmation prompts were doing before.

### Passing secrets in, safely

Don't put secrets in `devcontainer.json` — it's committed. Pass them from the
host at runtime:

```jsonc
// devcontainer.json
"remoteEnv": {
  "GITHUB_TOKEN": "${localEnv:GITHUB_TOKEN}"
}
```

The value comes from your host shell; the file stays clean.

### Honest caveats

Say these out loud so nobody leaves overconfident:

- A container is **isolation, not a security boundary**. It shares the host
  kernel. Against a determined attacker, it is not a VM.
- The agent still has **network access** by default. It can reach the internet
  and any service your container can route to. Lock that down with a firewall
  in `postCreate` if you need to.
- **Anything you bind-mount is in scope.** Mount your whole home directory and
  you've undone the isolation you came for.
- Bugs still ship. The sandbox limits what the agent can *touch*, not whether
  the code it writes is correct. Review the diff.

## Going further

- Multi-service (API + Postgres): swap `image` for `dockerComposeFile` + `service`.
- Testcontainers / building images inside: add the `docker-in-docker` feature.
- Zero local install: push to GitHub and open it in **GitHub Codespaces** — the
  same `devcontainer.json` drives it.
- Faster restores: bind-mount the host NuGet cache (commented example in
  `devcontainer.json`).

## Links

- Spec and schema — <https://containers.dev>
- Available features — <https://containers.dev/features>
- Prebuilt images — <https://github.com/devcontainers/images>
