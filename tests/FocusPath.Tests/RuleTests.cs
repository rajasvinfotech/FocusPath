using Xunit;using FocusPath.App.Application;using FocusPath.App.Domain;
namespace FocusPath.Tests;
public sealed class RuleTests
{
 [Fact]public void Fourth_active_goal_is_rejected(){var g=new Goal{Title="Fourth",WhyItMatters="Why",SuccessDefinition="Done"};var goals=Enumerable.Range(0,3).Select(i=>new Goal{Status=GoalStatus.Active}).ToList();var task=new ActionTask{GoalId=g.Id,Title="Create result"};var r=new GoalRules().ValidateActivation(g,goals,[task]);Assert.False(r.IsValid);}
 [Fact]public void Activation_requires_next_action(){var g=new Goal{Title="Goal",WhyItMatters="Why",SuccessDefinition="Done"};Assert.False(new GoalRules().ValidateActivation(g,[],[]).IsValid);}
 [Fact]public void Top_three_limit_is_enforced(){Assert.False(new GoalRules().ValidateTopThree(Enumerable.Range(0,4).Select(_=>Guid.NewGuid())).IsValid);}
 [Fact]public void Minimum_completion_counts_as_progress(){var p=new ProgressService().TaskGroupProgress([new ActionTask{Status=ActionTaskStatus.CompletedMinimum},new ActionTask{Status=ActionTaskStatus.Backlog}]);Assert.Equal(50,p);}
 [Fact]public void Cancelled_tasks_leave_denominator(){var p=new ProgressService().TaskGroupProgress([new ActionTask{Status=ActionTaskStatus.CompletedNormal},new ActionTask{Status=ActionTaskStatus.Cancelled}]);Assert.Equal(100,p);}
 [Fact]public void Vague_task_is_warned(){var r=new TaskQualityService().Evaluate(new ActionTask{Title="Improve English",EstimatedMinutes=180});Assert.True(r.IsLikelyVague);Assert.NotEmpty(r.Suggestions);}
 [Fact]public void Actionable_task_can_be_clean(){var r=new TaskQualityService().Evaluate(new ActionTask{Title="Create Goal entity",CompletionDefinition="Class compiles",EstimatedMinutes=30});Assert.False(r.Warnings.Any(x=>x.Contains("action verb",StringComparison.OrdinalIgnoreCase)));}
}
