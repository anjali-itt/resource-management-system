using FluentAssertions;
using PRM.Application.Projects.Health;
using PRM.Application.Tests.TestData;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.Projects.Health;

public class ProjectHealthCalculatorTests
{
    private static readonly ProjectHealthThresholds Thresholds = new(AmberRatioPercent: 70, RedRatioPercent: 40);
    private static readonly DateTime Now = new(2026, 07, 05, 0, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(ProjectStatus.PLANNED)]
    [InlineData(ProjectStatus.ON_HOLD)]
    [InlineData(ProjectStatus.COMPLETED)]
    public void NonActiveStatuses_AlwaysReturn_OnTrack(ProjectStatus status)
    {
        var project = Fakes.Project(1, managerUserId: 10, status: status);

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.ON_TRACK);
    }

    [Fact]
    public void FutureStartDate_ReturnsOnTrack()
    {
        var project = Fakes.Project(1, managerUserId: 10, startDate: Now.AddDays(10), endDate: Now.AddDays(100));

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.ON_TRACK);
    }

    [Fact]
    public void ZeroStoryPoints_ReturnsOnTrack()
    {
        var project = Fakes.Project(1, managerUserId: 10, startDate: Now.AddDays(-50), endDate: Now.AddDays(50), totalStoryPoints: 0);

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.ON_TRACK);
    }

    [Fact]
    public void OnTrack_WhenProgressRatioAboveAmberThreshold()
    {
        var project = Fakes.Project(
            1, managerUserId: 10,
            startDate: Now.AddDays(-50), endDate: Now.AddDays(50),
            totalStoryPoints: 100,
            milestones: new[] { Fakes.Milestone(1, 1, MilestoneStatus.DONE, storyPoints: 40) });

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.ON_TRACK);
    }

    [Fact]
    public void Attention_WhenProgressRatioBetweenRedAndAmber()
    {
        var project = Fakes.Project(
            1, managerUserId: 10,
            startDate: Now.AddDays(-50), endDate: Now.AddDays(50),
            totalStoryPoints: 100,
            milestones: new[] { Fakes.Milestone(1, 1, MilestoneStatus.DONE, storyPoints: 25) });

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.ATTENTION);
    }

    [Fact]
    public void AtRisk_WhenProgressRatioBelowRedThreshold()
    {
        var project = Fakes.Project(
            1, managerUserId: 10,
            startDate: Now.AddDays(-50), endDate: Now.AddDays(50),
            totalStoryPoints: 100,
            milestones: new[] { Fakes.Milestone(1, 1, MilestoneStatus.DONE, storyPoints: 10) });

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.AT_RISK);
    }

    [Fact]
    public void NonDoneMilestones_AreExcludedFromProgress()
    {
        var project = Fakes.Project(
            1, managerUserId: 10,
            startDate: Now.AddDays(-50), endDate: Now.AddDays(50),
            totalStoryPoints: 100,
            milestones: new[]
            {
                Fakes.Milestone(1, 1, MilestoneStatus.DONE, storyPoints: 10),
                Fakes.Milestone(2, 1, MilestoneStatus.IN_PROGRESS, storyPoints: 30),
                Fakes.Milestone(3, 1, MilestoneStatus.NOT_STARTED, storyPoints: 40),
            });

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.AT_RISK);
    }

    [Fact]
    public void StartAndEndSameDay_TreatsExpectedAs100()
    {
        var project = Fakes.Project(
            1, managerUserId: 10,
            startDate: Now.AddDays(-1), endDate: Now.AddDays(-1),
            totalStoryPoints: 100,
            milestones: new[] { Fakes.Milestone(1, 1, MilestoneStatus.DONE, storyPoints: 100) });

        var health = ProjectHealthCalculator.Calculate(project, Thresholds, Now);

        health.Should().Be(ProjectHealth.ON_TRACK);
    }
}
