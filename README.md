# PickleQ — Pickleball Open Play (full stack, ASP.NET Core 9 + Blazor)

One Visual Studio solution: **backend and frontend together**, all C#. The UI is
**Blazor Server** (interactive render mode) and calls the application layer
(CQRS + MediatR) in-process — no separate API or Node frontend to run. Real-time
updates ride the Blazor circuit, so the court board and queue refresh live for
every connected screen (organizer tablet + a projected board).

## Run it in Visual Studio 2022

1. Requires the **.NET 9 SDK** (VS 2022 17.12+). Open **`PickleQ.sln`**.
2. VS restores NuGet packages on first build. `PickleQ.Web` is the startup project.
3. Press **F5**. The browser opens to the app with a seeded demo session
   (12 players, 4 courts) ready to start.

No database setup needed: it runs on the **EF Core InMemory** provider by default.

> The .NET projects were authored to standard conventions but not compiled in the
> environment they were generated in (no NuGet access there). Give the solution one
> build in VS so packages restore.

## Using it

1. Pick the seeded **Friday Open Play** session (or create a new one).
2. Add any walk-ins, then **Start session** — everyone moves into the queue.
3. Each open court shows its **suggested four** (fairness-ranked, with live wait
   times). Click **Assign these**, or hit **Override** to hand-pick any four.
4. Court cards run independent timers: green → amber (≤90s) → red (overtime).
   **End game** scores it, re-queues the four, frees the court, re-suggests.
5. Open the same URL in a second tab/device to see live updates propagate.

## How the pieces fit

```
PickleQ.Domain          Entities + enums
PickleQ.Application     CQRS (MediatR), Result<T>, FluentValidation,
                        FairnessService, ports (IAppDbContext, IClock,
                        ISessionEventPublisher)
PickleQ.Infrastructure  EF Core AppDbContext, provider wiring, SystemClock
PickleQ.Web             Blazor Server UI. Components call ISender directly.
                        SessionNotifier implements ISessionEventPublisher and
                        pushes change events to every connected circuit.
```

The interesting parts:
- `Application/Fairness/FairnessService.cs` — normalized, weighted scoring.
- `Application/Features/Courts/AssignCourt.cs` and `Features/Games/EndGame.cs` —
  the transactional, re-validated state changes that prevent double-booking.
- `Web/Realtime/SessionNotifier.cs` — in-process pub/sub. Because the existing
  handlers already publish through `ISessionEventPublisher`, every assign/end-game
  fans out to all viewers with no extra plumbing.

## Switch to PostgreSQL

In `src/PickleQ.Web/appsettings.json`:

```json
"Database": { "Provider": "Postgres" },
"ConnectionStrings": { "Postgres": "Host=localhost;Database=pickleq;Username=postgres;Password=postgres" }
```

For production, replace `EnsureCreated()` in `Program.cs` with EF migrations
(`Add-Migration InitialCreate`; `Update-Database`), and compile Tailwind instead of
the CDN (`App.razor` currently loads the Tailwind Play CDN for zero-build styling).

## Left as TODO

Auth/roles, ReClub integration, the Member/SessionPlayer split, and notification/
audit persistence — same documented seams as before.

---

## What's new (v4)

1. **Add players mid-session** — the running board has a **+ Player** button; new players drop straight into the waiting queue.
2. **Editable "On deck" cards (drag-and-drop)** — drag a player onto another to swap them between the upcoming groups, or tap two players (touch-friendly), then **Assign to open court**.
3. **Delete session** — from the session list (any status) and from the live board.
4. **Win/Loss stats** — End Game now records **Team A won / B won / no score**; the **Stats** button shows wins, losses, games, and play time per player.
5. **ReClub import (scaffold)** — Setup screen lists upcoming ReClub events and imports an event's players into a new session. Runs on an offline **Stub** by default; set `"ReClub": { "Mode": "Http", "BaseUrl": ..., "ApiKey": ... }` once you have ReClub API access. ReClub has no public API today, so the HTTP adapter's endpoints/JSON are placeholders to fill in (see `Infrastructure/ReClub/HttpReClubGateway.cs`).
6. **Second-screen / TV display** — **Display ↗** opens a read-only, large-format board at `/display/{sessionId}` for a projector or second monitor; it updates live.
7. **Player photos** — players carry a `PhotoUrl` (populated by ReClub import); avatars show on court cards, the stats table, and the display screen, falling back to a skill dot when there's no photo.

Clean architecture is preserved throughout: new work is CQRS commands/queries in **Application** (`Features/Stats`, `Features/ReClub`), a `IReClubGateway` port with Stub/Http adapters in **Infrastructure**, and Blazor components in **Web** that call MediatR.
