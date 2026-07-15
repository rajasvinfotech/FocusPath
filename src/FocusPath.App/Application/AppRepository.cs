using FocusPath.App.Domain;
using FocusPath.App.Infrastructure;
namespace FocusPath.App.Application;
public sealed class AppRepository
{
 private readonly ILocalStorageService storage;
 public AppRepository(ILocalStorageService storage)=>this.storage=storage;
 public UserProfile? Profile {get;set;} public AppSettings Settings {get;set;}=new(); public List<LifeArea> LifeAreas {get;set;}=[]; public List<NinetyDayFocus> Focuses {get;set;}=[]; public List<Goal> Goals {get;set;}=[]; public List<Milestone> Milestones {get;set;}=[]; public List<GoalChunk> Chunks {get;set;}=[]; public List<ActionTask> Tasks {get;set;}=[]; public List<DailyPlan> DailyPlans {get;set;}=[]; public List<Commitment> Commitments {get;set;}=[]; public List<FocusSession> FocusSessions {get;set;}=[]; public List<BrainDumpItem> BrainDump {get;set;}=[]; public List<Habit> Habits {get;set;}=[]; public List<HabitLog> HabitLogs {get;set;}=[]; public List<DailyReflection> Reflections {get;set;}=[]; public List<WeeklyReview> WeeklyReviews {get;set;}=[]; public List<PersonalReason> Reasons {get;set;}=[]; public List<IdentityStatement> Identities {get;set;}=[]; public List<NotificationSchedule> NotificationSchedules {get;set;}=[]; public List<DayRecord> DayRecords {get;set;}=[];
 public async Task LoadAsync(CancellationToken ct=default)
 {
  Profile=(await storage.GetAllAsync<UserProfile>("profile.json",ct)).FirstOrDefault(); Settings=(await storage.GetAllAsync<AppSettings>("settings.json",ct)).FirstOrDefault()??new();
  LifeAreas=(await storage.GetAllAsync<LifeArea>("life-areas.json",ct)).ToList(); Focuses=(await storage.GetAllAsync<NinetyDayFocus>("ninety-day-focuses.json",ct)).ToList(); Goals=(await storage.GetAllAsync<Goal>("goals.json",ct)).ToList(); Milestones=(await storage.GetAllAsync<Milestone>("milestones.json",ct)).ToList(); Chunks=(await storage.GetAllAsync<GoalChunk>("chunks.json",ct)).ToList(); Tasks=(await storage.GetAllAsync<ActionTask>("tasks.json",ct)).ToList(); DailyPlans=(await storage.GetAllAsync<DailyPlan>("daily-plans.json",ct)).ToList(); Commitments=(await storage.GetAllAsync<Commitment>("commitments.json",ct)).ToList(); FocusSessions=(await storage.GetAllAsync<FocusSession>("focus-sessions.json",ct)).ToList(); BrainDump=(await storage.GetAllAsync<BrainDumpItem>("brain-dump.json",ct)).ToList(); Habits=(await storage.GetAllAsync<Habit>("habits.json",ct)).ToList(); HabitLogs=(await storage.GetAllAsync<HabitLog>("habit-logs.json",ct)).ToList(); Reflections=(await storage.GetAllAsync<DailyReflection>("daily-reflections.json",ct)).ToList(); WeeklyReviews=(await storage.GetAllAsync<WeeklyReview>("weekly-reviews.json",ct)).ToList(); Reasons=(await storage.GetAllAsync<PersonalReason>("personal-reasons.json",ct)).ToList(); Identities=(await storage.GetAllAsync<IdentityStatement>("identity-statements.json",ct)).ToList(); NotificationSchedules=(await storage.GetAllAsync<NotificationSchedule>("notification-schedules.json",ct)).ToList(); DayRecords=(await storage.GetAllAsync<DayRecord>("day-records.json",ct)).ToList();
 }
 public Task SaveProfileAsync(CancellationToken ct=default)=>storage.SaveAllAsync<UserProfile>("profile.json",Profile is null?Array.Empty<UserProfile>():new[]{Profile},ct);
 public Task SaveSettingsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<AppSettings>("settings.json",new[]{Settings},ct);
 public Task SaveLifeAreasAsync(CancellationToken ct=default)=>storage.SaveAllAsync<LifeArea>("life-areas.json",LifeAreas,ct);
 public Task SaveFocusesAsync(CancellationToken ct=default)=>storage.SaveAllAsync<NinetyDayFocus>("ninety-day-focuses.json",Focuses,ct);
 public Task SaveGoalsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<Goal>("goals.json",Goals,ct);
 public Task SaveMilestonesAsync(CancellationToken ct=default)=>storage.SaveAllAsync<Milestone>("milestones.json",Milestones,ct);
 public Task SaveChunksAsync(CancellationToken ct=default)=>storage.SaveAllAsync<GoalChunk>("chunks.json",Chunks,ct);
 public Task SaveTasksAsync(CancellationToken ct=default)=>storage.SaveAllAsync<ActionTask>("tasks.json",Tasks,ct);
 public Task SaveDailyPlansAsync(CancellationToken ct=default)=>storage.SaveAllAsync<DailyPlan>("daily-plans.json",DailyPlans,ct);
 public Task SaveCommitmentsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<Commitment>("commitments.json",Commitments,ct);
 public Task SaveFocusSessionsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<FocusSession>("focus-sessions.json",FocusSessions,ct);
 public Task SaveBrainDumpAsync(CancellationToken ct=default)=>storage.SaveAllAsync<BrainDumpItem>("brain-dump.json",BrainDump,ct);
 public Task SaveHabitsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<Habit>("habits.json",Habits,ct);
 public Task SaveHabitLogsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<HabitLog>("habit-logs.json",HabitLogs,ct);
 public Task SaveReflectionsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<DailyReflection>("daily-reflections.json",Reflections,ct);
 public Task SaveWeeklyReviewsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<WeeklyReview>("weekly-reviews.json",WeeklyReviews,ct);
 public Task SaveReasonsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<PersonalReason>("personal-reasons.json",Reasons,ct);
 public Task SaveIdentitiesAsync(CancellationToken ct=default)=>storage.SaveAllAsync<IdentityStatement>("identity-statements.json",Identities,ct);
 public Task SaveSchedulesAsync(CancellationToken ct=default)=>storage.SaveAllAsync<NotificationSchedule>("notification-schedules.json",NotificationSchedules,ct);
 public Task SaveDayRecordsAsync(CancellationToken ct=default)=>storage.SaveAllAsync<DayRecord>("day-records.json",DayRecords,ct);
}
public sealed class AppInitializationService
{
 readonly AppRepository repo; readonly AppState state; readonly CommitmentReminderScheduler scheduler;
 public AppInitializationService(AppRepository repo,AppState state,CommitmentReminderScheduler scheduler){this.repo=repo;this.state=state;this.scheduler=scheduler;}
 public async Task InitializeAsync(){await repo.LoadAsync(); if(repo.LifeAreas.Count==0){string[] n=["Health","Career","Business","Money","Communication","Learning","Relationships","Personal Growth","Mental Wellbeing","Spirituality","Lifestyle","Contribution"]; repo.LifeAreas=n.Select((x,i)=>new LifeArea{Name=x,SortOrder=i}).ToList();await repo.SaveLifeAreasAsync();} await scheduler.ReconcileAsync();state.MarkInitialized();}
}
