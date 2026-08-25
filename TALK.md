# Dev Containers in 15 Minutes — Speaker Notes

**Venue:** KCDNUG · **Length:** ~15 min · **Format:** intro + live demo

**Deck:** <https://claude.ai/code/artifact/33c1e583-f836-4e3d-bb5b-97446ec7e75f>
(arrows to move, `N` toggles these notes on the slide, `F` fullscreen)

## Verified on this machine, 2026-08-25

The container was built and exercised end to end before the talk:

- `devcontainer up` — success, user `vscode`, workspace `/workspaces/DevContainers`
- `dotnet build` — succeeded, 0 warnings
- `claude --version` — 2.1.245, installed at `/usr/local/share/nvm/current/bin/claude`
- `GET /whoami` returned:
  ```json
  {"machine":"40a31ca9fcbb","os":"Debian GNU/Linux 12 (bookworm)","arch":"X64",
   "dotnet":".NET 9.0.10","user":"vscode","inContainer":true}
  ```

**Use the version gap as your punchline.** Your host SDK is
`10.0.400-preview`; the container reports `.NET 9.0.10`. Run
`dotnet --version` in both terminals back to back — same repo, two different
SDKs, and you installed neither one for this project.

One quirk worth knowing: run `devcontainer` commands from **PowerShell**, not
Git Bash. Git Bash mangles the Windows paths in Docker's label filters and the
CLI fails with a confusing "error setting up the container."

## Before you walk up

- [ ] Docker Desktop **running** (check the whale icon — this is the #1 demo killer)
- [ ] Container prebuilt: `devcontainer up --workspace-folder C:\dev\talks\DevContainers`
- [ ] Two terminals open: one on the **host**, one you'll use for the container
- [ ] Browser tab ready on `http://localhost:5080/whoami`
- [ ] VS Code zoom cranked up (`Ctrl+=` ×3) — back row can't read 12pt
- [ ] Deck open, arrow keys work
- [ ] Wi-Fi check: the demo works offline once the image is cached, but the
      *first* build needs network. Prebuild regardless.

**Fallback if Docker dies on stage:** the container is already built and the
README has the output. Talk through `devcontainer.json` on screen and show
`/whoami` results from a screenshot. Don't debug live — you have 15 minutes.

---

## Timing

14 slides. This is tight for 15 minutes — see the cut list below.

| Time | Slides | Section | Beat |
|---|---|---|---|
| 0:00–1:30 | 1–2 | The problem | Onboarding pain, everyone nods |
| 1:30–3:30 | 3–4 | What a dev container is | One file, three things |
| 3:30–7:30 | 5–6 | **Demo: the file** | Walk `devcontainer.json`, reopen, `/whoami` |
| 7:30–11:00 | 7–9 | **The agent angle** | Blast radius — the real payoff |
| 11:00–12:30 | 10–11 | Persistence | Volumes, dotfiles, Copilot |
| 12:30–13:45 | 12 | Caveats | Be honest, stay credible |
| 13:45–15:00 | 13–14 | Further + close | QR / repo URL |

**Checkpoint: you want to be leaving the `/whoami` demo at 7:30.** If you're
past 8:30 there, start cutting.

**Cut in this order:**
1. The `/talks` endpoint in the demo — `/whoami` alone makes the point.
2. Slide 13 (going further) — the perf tip is the only line worth saving; say
   it as an aside on slide 12.
3. Slide 11 (dotfiles / Copilot) — fold it into one sentence on slide 10:
   "dotfiles are a user setting, and Copilot auth forwards from the host
   automatically."
4. Slide 2 (the pain list) — if the hands went up on your opening question,
   the room has already made this slide's argument for you.

**Never cut slide 12 (caveats).** Naming the limits is what buys you the
credibility for everything else.

---

## 0:00 — The problem (2 min)

Open with the shared trauma. Ask for hands:

> "Who has onboarded onto a project where the README said 'just run npm
> install' and you lost a day and a half?"

Hands go up. That's your buy-in.

The story we all know:
- New dev joins. `README.md` says six install steps. Three are out of date.
- Someone's on .NET 8, someone's on 9, CI is on something else.
- The bug only reproduces on one person's machine and nobody knows why.
- You upgrade a global SDK for project A and break project B.

The root cause: **the environment is tribal knowledge, and the code is version
controlled.** Those are two different sources of truth and they drift.

> "Dev containers make the environment a file in the repo. That's the whole idea.
> Everything else is detail."

## 2:00 — What it actually is (2 min)

A dev container is **a Docker container you develop *inside of*, described by
one JSON file in your repo.**

Not a deploy artifact. Not a production image. A dev machine, defined as code.

Three things it gives you:
1. **The tools** — SDKs, CLIs, runtimes, at pinned versions
2. **The editor setup** — extensions and settings install *into* the container
3. **A setup script** — the stuff the README used to tell you to do by hand

Key point for the .NET crowd, say it plainly:

> "Your code runs on Linux in the container. Your editor stays native on
> Windows. You are not remoting into a slow VM — the UI is local, the
> compiler is in the box."

It's an open spec (containers.dev), not a VS Code feature. Visual Studio,
Rider, GitHub Codespaces, and a plain CLI all read the same file.

## 4:00 — DEMO: the file (4 min)

**This is the core of the talk. Slow down here.**

1. Open `.devcontainer/devcontainer.json`. Scroll top to bottom and narrate:
   - `image` — "someone else maintains and patches this"
   - `features` — "composable installers. I wanted Node and the GitHub CLI.
     Two lines. No Dockerfile."
   - `forwardPorts` — "container port shows up on my host"
   - `postCreateCommand` — "this is where 'clone and go' comes from"
   - `customizations.vscode.extensions` — "the whole team gets the same
     analyzers. Nobody's missing a formatter."

2. Command Palette → **Reopen in Container**.
   Since it's prebuilt this is fast. While it attaches, say:

   > "First time, this pulls an image and takes a few minutes. After that it's
   > cached. And this is the last time anyone on the team does setup."

3. In the **container** terminal:
   ```bash
   dotnet run --project src/KcdnugApi
   ```

4. Hit `http://localhost:5080/whoami` in your **host** browser.
   **This is the moment.** Point at the screen:

   > "My browser is on Windows 11. That hostname is a Linux container. Same
   > URL, same repo, and I never installed .NET 9 on this laptop."

5. Bonus if time: `dotnet --version` on the host vs in the container, side by
   side. Different numbers, same repo. Sells it instantly.

## 8:00 — The agent angle (4 min)

Transition line:

> "So that's the 2019 pitch for dev containers, and it's a good one. Here's why
> I think they got *more* interesting in the last couple of years."

The setup — be honest about the discomfort:

> "When you run a coding agent on your laptop, it runs as you. It can read
> every repo you have, your SSH keys, your cloud credentials, your browser
> profile. That's why it asks permission constantly — because the honest answer
> to 'what can this thing touch?' is 'everything I can touch.'"

The move:

> "Put the agent in the container and that question finally has a boring
> answer."

Show `.devcontainer/post-create.sh` — the agent is installed *in the box*.
Then show `.claude/settings.json`:

> "The agent's rules of engagement are checked into the repo. Reviewed in a PR,
> like anything else. Everyone who clones this inherits them."

Then run `claude` in the container terminal and give it something small and
real — let it build, or add an endpoint. While it works, land the four points:

- **Filesystem** — it sees this folder. Not `~/.ssh`, not your other 30 repos.
- **Credentials** — only env vars you deliberately passed in. Scope a
  throwaway token instead of mounting your whole `~/.aws`.
- **Blast radius** — worst case you rebuild the container. Coffee break, not
  an incident.
- **Reproducibility** — the agent's environment is the same one CI uses, so
  "it worked when the agent ran it" actually means something.

The line to land it:

> "The sandbox does the job the confirmation prompts were doing. That's what
> makes turning the agent loose an engineering decision instead of a shrug."

## 11:00 — Persistence (1.5 min)

Set it up as the objection the room is already forming:

> "Okay, but if I throw the container away, do I reconfigure everything every
> time? My history, my agent settings, my aliases?"

Three answers, and the split is the interesting part:

**Named volumes** for state the container generates — bash history and
`~/.claude` (your theme, default model, personal permission rules, session
history). Show the `mounts` block on the slide.

> "These are volumes, not bind mounts. Docker manages the storage — I get
> persistence without handing the container a path on my laptop. I didn't give
> back the isolation I came for."

**A dotfiles repo** for personal preferences — and stress that it's a *VS Code
user setting*, not a repo setting:

> "My aliases follow me into every container I ever build. They don't get
> imposed on my teammates through this repo."

**Nothing at all** for Copilot — VS Code forwards the host auth session to the
extension in the container.

The organizing line:

> "Team config goes in the repo. Personal config follows the person.
> Credentials stay out of both."

### Live demo if you have the time (30 sec, high impact)

```bash
# in the container
echo "remember-this-command"        # any command, it lands in history
exit
devcontainer up --workspace-folder . --remove-existing-container
# reattach, press up-arrow -- it's there, in a brand new container
```

I verified this end to end: container ID changed from `31a26033` to
`860154be`, and both `/commandhistory/.bash_history` and `~/.claude` survived.

## 12:30 — Caveats (1.25 min)

**Don't skip this.** Being the person who names the limits is what makes the
rest credible to a room of senior devs.

- A container is **isolation, not a security boundary** — shared kernel. It's
  not a VM and you shouldn't pitch it as one.
- The agent still has **network access** by default. Firewall it in
  `postCreate` if that matters to you.
- **Anything you bind-mount is in scope.** Mount your home directory and
  you've undone the thing you came for.
- **Persisted config can hold credentials.** The volume that keeps your agent
  signed in is holding a token. Fine trade — make it on purpose.
- It doesn't make the agent's code correct. **Still review the diff.**

Then, going further (fast, one line each):
- Multi-service? `dockerComposeFile` instead of `image` — API plus Postgres.
- Need Docker inside? `docker-in-docker` feature. Testcontainers works.
- Zero local install? Push to GitHub, open in Codespaces. Same file.

## 14:00 — Close (1 min)

> "One file. Your environment stops being tribal knowledge, and your agent gets
> a room it can't wander out of. That's the talk."

Repo URL / QR on the last slide. Offer to hang around for questions.

---

## Likely questions

**"How slow is it really?"**
First build, minutes. After that, seconds to attach. File I/O on Windows is the
one to watch — keep the source *inside* the container's filesystem or use WSL2
as the backend. Bind-mounting a Windows drive into Linux is the slow path.

**"Does this work with Visual Studio, not VS Code?"**
Yes — VS 2022 supports dev containers, though the experience is less mature than
VS Code's. Rider supports them too. It's an open spec.

**"What about our licensed/proprietary tooling?"**
Depends on the license terms for containerized use. Check before you assume.
Some vendors charge per container instance.

**"Can I use this with our existing Dockerfile?"**
Yes — `"build": { "dockerfile": "../Dockerfile" }`. But your *production*
Dockerfile is usually a bad dev container: it's minimal on purpose. Most teams
keep a separate dev one.

**"Does the agent need its own API key in there?"**
Yes, and pass it via `remoteEnv` from your host environment rather than putting
it in the committed file — same rule as any other secret.

**"Can I share one volume across all my projects?"**
Yes — volume names are global to the Docker host, so pointing several repos at
`source=my-claude-config` gives them one shared config. Trade-off: they also
share history and session state, which is usually what you want for agent
settings and usually not what you want for shell history.

**"Where do those volumes actually live, and how do I clear them?"**
`docker volume ls`, and `docker volume rm kcdnug-claude`. They survive
container deletion, image pruning, and `docker system prune` unless you pass
`--volumes` — which is the point, and also the gotcha if you were expecting a
clean slate.

**"Doesn't mounting my config back in defeat the isolation?"**
Good question, and partly yes — that's why the split matters. A named volume
is Docker-managed storage, not a window onto your host filesystem, so the
container still can't see `~/.ssh` or your other repos. But if the persisted
config contains a signed-in session, you are choosing to keep a credential in
the box. Reasonable trade; just not a free one.

**"Isn't this just a VM?"**
Containers share the host kernel, so they're much lighter and start in seconds.
Trade-off is weaker isolation. For a dev environment that trade is usually right.
