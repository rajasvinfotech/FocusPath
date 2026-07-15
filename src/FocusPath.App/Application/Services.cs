using FocusPath.App.Domain;
namespace FocusPath.App.Application;
public interface IClock { DateTimeOffset Now { get; } DateOnly Today { get; } }
public sealed class SystemClock : IClock { public DateTimeOffset Now => DateTimeOffset.Now; public DateOnly Today => DateOnly.FromDateTime(DateTime.Today); }
public sealed record ValidationIssue(string Code,string Message);
public sealed record ValidationResult(bool IsValid,IReadOnlyList<ValidationIssue> Issues) { public static ValidationResult Success()=>new(true,[]); public static ValidationResult Fail(params ValidationIssue[] i)=>new(false,i); }
public sealed class GoalRules
{
 public ValidationResult ValidateActivation(Goal goal,IReadOnlyCollection<Goal> goals,IReadOnlyCollection<ActionTask> tasks)
 {
  var issues=new List<ValidationIssue>();
  if(string.IsNullOrWhiteSpace(goal.Title)) issues.Add(new("goal.title","Title is required."));
  if(string.IsNullOrWhiteSpace(goal.WhyItMatters)) issues.Add(new("goal.why","Why it matters is required before activation."));
  if(string.IsNullOrWhiteSpace(goal.SuccessDefinition)) issues.Add(new("goal.success","Success definition is required before activation."));
  if(goal.TargetDate<goal.StartDate) issues.Add(new("goal.date","Target date cannot precede start date."));
  if(goals.Count(x=>x.Status==GoalStatus.Active && x.Id!=goal.Id)>=3) issues.Add(new("goal.limit","Pause or complete an active goal before activating another."));
  if(!tasks.Any(x=>x.GoalId==goal.Id && x.Status is not (ActionTaskStatus.CompletedNormal or ActionTaskStatus.CompletedMinimum or ActionTaskStatus.Cancelled or ActionTaskStatus.Skipped))) issues.Add(new("goal.next","This goal has no clear next action. Break it into a smaller step before continuing."));
  return new(issues.Count==0,issues);
 }
 public ValidationResult ValidateTopThree(IEnumerable<Guid> ids)=>ids.Distinct().Count()<=3?ValidationResult.Success():ValidationResult.Fail(new ValidationIssue("day.top3","No more than three Daily Top Tasks are allowed."));
}
public sealed record TaskQualityResult(bool IsLikelyVague,IReadOnlyList<string> Warnings,IReadOnlyList<string> Suggestions);
public sealed class TaskQualityService
{
 static readonly string[] verbs=["create","write","design","test","review","record","complete","call","send","open","implement","read","practice","plan","fix","build","draft","organize"];
 public TaskQualityResult Evaluate(ActionTask task)
 {
  var t=task.Title.Trim(); var warnings=new List<string>();
  if(t.Length<5) warnings.Add("The title is very short.");
  if(!verbs.Any(v=>t.StartsWith(v+" ",StringComparison.OrdinalIgnoreCase))) warnings.Add("Start with a visible action verb.");
  if(new[]{"work on","improve","learn everything","finish project"}.Any(x=>t.Contains(x,StringComparison.OrdinalIgnoreCase))) warnings.Add("This task may be too broad.");
  if(task.EstimatedMinutes>120) warnings.Add("Split work longer than one focused session.");
  if(string.IsNullOrWhiteSpace(task.CompletionDefinition)) warnings.Add("Add a visible completion condition.");
  var s=new List<string>();
  if(t.Contains("english",StringComparison.OrdinalIgnoreCase)) s.AddRange(["Record a two-minute English self-introduction","Learn and use five workplace phrases","Speak aloud for ten minutes"]);
  else s.AddRange(["Create the first visible deliverable","Work for five focused minutes","Define one result that can be checked"]);
  return new(warnings.Count>0,warnings,s);
 }
}
public sealed class ProgressService
{
 public decimal TaskGroupProgress(IEnumerable<ActionTask> tasks)
 {
  var required=tasks.Where(t=>t.Status is not (ActionTaskStatus.Cancelled or ActionTaskStatus.Skipped)).ToList();
  if(required.Count==0) return 0;
  return Math.Round(required.Count(t=>t.Status is ActionTaskStatus.CompletedNormal or ActionTaskStatus.CompletedMinimum)*100m/required.Count,1);
 }
 public void Recalculate(List<Goal> goals,List<Milestone> milestones,List<GoalChunk> chunks,List<ActionTask> tasks)
 {
  foreach(var c in chunks) c.ProgressPercentage=TaskGroupProgress(tasks.Where(t=>t.ChunkId==c.Id));
  foreach(var m in milestones){var cs=chunks.Where(c=>c.MilestoneId==m.Id&&!c.IsOptional).ToList();m.ProgressPercentage=cs.Count==0?TaskGroupProgress(tasks.Where(t=>t.MilestoneId==m.Id)):Math.Round(cs.Average(c=>c.ProgressPercentage),1);}
  foreach(var g in goals){var ms=milestones.Where(m=>m.GoalId==g.Id&&!m.IsOptional).ToList();g.ProgressPercentage=ms.Count==0?TaskGroupProgress(tasks.Where(t=>t.GoalId==g.Id)):Math.Round(ms.Average(m=>m.ProgressPercentage),1);}
 }
}
public sealed class RecommendationService
{
 public IReadOnlyList<ActionTask> Recommend(IEnumerable<ActionTask> tasks,IEnumerable<Goal> goals,int minutes,EnergyLevel energy)
 {
  var active=goals.Where(g=>g.Status==GoalStatus.Active).ToDictionary(g=>g.Id);
  return tasks.Where(t=>t.Status is ActionTaskStatus.Backlog or ActionTaskStatus.Planned or ActionTaskStatus.Today)
   .Where(t=>t.EstimatedMinutes<=Math.Max(minutes,15) && (int)t.EnergyRequirement<=(int)energy+1)
   .OrderByDescending(t=>t.IsNonNegotiable).ThenByDescending(t=>t.Priority).ThenBy(t=>t.DueDate??DateOnly.MaxValue)
   .ThenByDescending(t=>t.GoalId.HasValue&&active.ContainsKey(t.GoalId.Value)).ThenByDescending(t=>t.DeferralCount).Take(3).ToList();
 }
}
public sealed class AppState { public event EventHandler? Changed; public bool IsInitialized { get; private set; } public FocusSession? ActiveSession { get; set; } public void MarkInitialized(){IsInitialized=true;Changed?.Invoke(this,EventArgs.Empty);} public void Notify()=>Changed?.Invoke(this,EventArgs.Empty); }
