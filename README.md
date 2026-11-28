# Life Manager

A personal habit and reminder tracker built with **Blazor (Interactive Server)** and **ASP.NET Core**, using **EF Core + SQLite** for storage.

## Run it

Requires the .NET 10 SDK.

```bash
cd LifeManager
dotnet run
```

Then open http://localhost:5080. The SQLite database (`lifemanager.db`) is created automatically on first run.

Using .NET 8 or 9 instead? Change `TargetFramework` in `LifeManager.csproj` (for example `net9.0`) and the EF Core package version to match (`9.0.*`).

## Features

- **Dashboard**: today's habits (tap to check off), streak summary, overdue and upcoming reminders.
- **Habits**: add habits with an emoji and weekly target, check off any of the last 7 days, see current streak, best streak and weekly progress.
- **Reminders**: due date and time, notes, priority, and repeat (daily, weekly, monthly). Completing a repeating reminder rolls it forward to the next occurrence.
- **Due notifications**: a background worker checks every 15 seconds. When a reminder becomes due, any open browser tab shows an in-app toast, plus a desktop notification if you click "Enable notifications" in the sidebar.

## Project layout

| Path | Purpose |
| --- | --- |
| `Models/` | `Habit`, `HabitCheckIn`, `Reminder` entities |
| `Data/AppDbContext.cs` | EF Core context (one check-in per habit per day) |
| `Services/HabitService.cs` | CRUD, check-in toggling, streak calculation |
| `Services/ReminderService.cs` | CRUD, repeat logic, claiming due reminders |
| `Services/ReminderWorker.cs` | Background polling for due reminders |
| `Services/ReminderNotifier.cs` | Pushes due events to open Blazor circuits |
| `Components/Pages/` | Dashboard, Habits, Reminders pages |

## Notes and limits

- Notifications only reach you while the app is running and a browser tab is open. A reminder that comes due while no tab is open is not re-announced; it appears as overdue on the dashboard.
- There is no login, so it is intended for local personal use. Add ASP.NET Core Identity before exposing it to a network.
- The database uses `EnsureCreated()` for simplicity. If you later change the models, delete `lifemanager.db` or switch to EF Core migrations.
- All times use the server machine's local time zone.
