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

## Keeping your setup across rebuilds

The usual objection: "if the container is disposable, do I reconfigure my
whole world every time I rebuild?" No. Split it three ways.

### 1. Named volumes — for state the container generates

Docker-managed storage that outlives any individual container. Crucially these
are **volumes, not bind mounts**, so nothing on your host filesystem is exposed
— you get persistence without giving back the isolation.

```jsonc
"mounts": [
  "source=kcdnug-bashhistory,target=/commandhistory,type=volume",
  "source=kcdnug-claude,target=/home/vscode/.claude,type=volume"
],
"remoteEnv": {
  "HISTFILE": "/commandhistory/.bash_history",
  "PROMPT_COMMAND": "history -a"   // append after every command
}
```

`~/.claude` holds your user-level Claude Code settings — theme, default model,
your own permission rules — plus session history. Mounting it means a rebuild
doesn't cost you any of that. (`CLAUDE_CONFIG_DIR` relocates the whole
directory if you'd rather point it somewhere else.)

Volume mount points are created root-owned, so `post-create.sh` chowns them:

```bash
sudo chown -R "$(whoami)": /commandhistory "$HOME/.claude"
```

**Verified:** write to history, `devcontainer up --remove-existing-container`,
and the history is still there in a container with a brand-new ID.

### 2. A dotfiles repo — for personal preferences

This is a **VS Code user setting**, not a repo setting, which is exactly the
point: your aliases follow you into every container you ever build, without
being imposed on teammates through this repo.

```jsonc
// your VS Code settings.json
"dotfiles.repository": "your-gh-id/dotfiles",
"dotfiles.targetPath": "~/dotfiles",
"dotfiles.installCommand": "install.sh"
```

### 3. Nothing at all — for Copilot and GitHub sign-in

VS Code brokers its authentication session from the host through to extensions
running in the container, so Copilot generally picks up your existing sign-in
with no configuration. Worth knowing: this has a history of flaking, and
sign-in inside a container sometimes hangs. It's a known issue rather than
something you misconfigured.

The organizing principle: **team config goes in the repo, personal config
follows the person, and credentials stay out of both.**

### Honest caveats

Say these out loud so nobody leaves overconfident:

- A container is **isolation, not a security boundary**. It shares the host
  kernel. Against a determined attacker, it is not a VM.
- The agent still has **network access** by default. It can reach the internet
  and any service your container can route to. Lock that down with a firewall
  in `postCreate` if you need to.
- **Anything you bind-mount is in scope.** Mount your whole home directory and
  you've undone the isolation you came for.
- **Persisted config can hold credentials.** A volume that keeps your agent
  signed in is a volume holding a token. That's a reasonable trade, but make
  it deliberately rather than by accident.
- Bugs still ship. The sandbox limits what the agent can *touch*, not whether
  the code it writes is correct. Review the diff.

## Going further

- Multi-service (API + Postgres): swap `image` for `dockerComposeFile` + `service`.
- Testcontainers / building images inside: add the `docker-in-docker` feature.
- Zero local install: push to GitHub and open it in **GitHub Codespaces** — the
  same `devcontainer.json` drives it.
- Faster restores: bind-mount the host NuGet cache (commented example in
  `devcontainer.json`).

## License

[MIT](LICENSE) — take it, fork it, use it for your own talk.

## Links

- Spec and schema — <https://containers.dev>
- Available features — <https://containers.dev/features>
- Prebuilt images — <https://github.com/devcontainers/images>
