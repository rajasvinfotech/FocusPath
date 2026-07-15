# Razor compilation fixes

This revision resolves the Razor errors shown after the Windows packaging fix.

## Changes

- Renamed `Pages/Task.razor` to `Pages/TaskDetails.razor`.
  - A Razor file creates a component class from its file name.
  - The generated `FocusPath.App.Pages.Task` type shadowed `System.Threading.Tasks.Task` in every page in the same namespace, producing CS1983 for valid `async Task` handlers.
  - The route remains `/tasks/{Id:guid}`.
- Renamed `Pages/WeeklyReview.razor` to `Pages/WeeklyReviewPage.razor`.
  - This avoids a component/domain-type collision with `FocusPath.App.Domain.WeeklyReview`.
  - The route remains `/review/weekly`.
- Added `@using FocusPath.App.Infrastructure` to `_Imports.razor`.
  - This resolves `CommitmentService`, `FocusTimerService`, `BackupService`, and `ILocalNotificationService` in Razor pages.
- Added `@using Microsoft.AspNetCore.Components.Web` to `_Imports.razor`.
  - This resolves `ErrorBoundary`, `ChildContent`, and `ErrorContent` in `AppLayout.razor`.

## Clean rebuild

1. Close Visual Studio.
2. Delete `.vs`, `bin`, and `obj` from the extracted solution.
3. Reopen `FocusPath.sln`.
4. Run **Build > Clean Solution**.
5. Run **Build > Rebuild Solution**.
