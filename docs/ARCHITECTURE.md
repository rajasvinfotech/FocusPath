# Architecture

Modular monolith in one MAUI project with logical Domain, Application, Infrastructure, Components, and Pages boundaries. Domain types have no MAUI dependency. Relationships use Guid identifiers; collections are serialized separately. Services are registered through dependency injection. Storage performs lock-protected temporary writes and replacement, plus quarantine on corrupt reads.

## Decisions
1. JSON files instead of a database to satisfy local-device-only requirements.
2. One active 90-day focus, at most three active goals, at most three Daily Top tasks, and at most one primary commitment per date.
3. Timestamp-based focus sessions instead of decrement-only timers.
4. Android AlarmManager and notification channels behind a cross-platform abstraction.
5. Deterministic task-quality and recommendation algorithms; no remote AI.
6. Backups are complete versioned JSON envelopes validated before replacement.

## Data files
`profile.json`, `life-areas.json`, `ninety-day-focuses.json`, `goals.json`, `milestones.json`, `chunks.json`, `tasks.json`, `daily-plans.json`, `commitments.json`, `focus-sessions.json`, `habits.json`, `habit-logs.json`, `brain-dump.json`, `daily-reflections.json`, `weekly-reviews.json`, `personal-reasons.json`, `identity-statements.json`, `notification-schedules.json`, `day-records.json`, `settings.json`.

## Technical limitations
Android can suppress or delay alarms, revoke permission, force-stop the app, or remove scheduled work after uninstall. Exact alarms may require user-granted special access. Windows notifications are represented by a safe in-app/no-op implementation in this source baseline. The application never claims guaranteed reminders.
