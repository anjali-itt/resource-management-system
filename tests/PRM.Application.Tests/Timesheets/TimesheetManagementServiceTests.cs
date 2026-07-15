using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Timesheets;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Timesheets;
using PRM.Domain.Entities;
using Xunit;

namespace PRM.Application.Tests.Timesheets;

public class TimesheetManagementServiceTests
{
    private readonly Mock<ITimesheetRepository> _timesheets = new();
    private readonly Mock<IAllocationRepository> _allocations = new();
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IActivityTagRepository> _activityTags = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly TimesheetManagementService _service;

    private const int UserId = 100;
    private const int EmployeeId = 5;
    private const int ProjectId = 7;
    private const int ActivityTagId = 3;

    public TimesheetManagementServiceTests()
    {
        _activityTags.Setup(a => a.ListIdsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { ActivityTagId });
        _service = new TimesheetManagementService(_timesheets.Object, _allocations.Object, _employees.Object, _activityTags.Object, _uow.Object);
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenNoEmployeeProfile()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync((Employee?)null);

        var result = await _service.SubmitAsync(UserId, Request());

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_ForFutureWeek()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));

        var future = new SubmitTimesheetRequest(DateTime.UtcNow.Date.AddDays(30), new[] { new TimesheetEntryInput(ProjectId, ActivityTagId, 8) });
        var result = await _service.SubmitAsync(UserId, future);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenDuplicate()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));
        _timesheets.Setup(t => t.GetByEmployeeAndWeekAsync(EmployeeId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Timesheet());

        var result = await _service.SubmitAsync(UserId, Request());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already");
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenNoEntries()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));

        var request = new SubmitTimesheetRequest(DateTime.UtcNow.Date.AddDays(-7), Array.Empty<TimesheetEntryInput>());
        var result = await _service.SubmitAsync(UserId, request);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenAllHoursZero()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));

        var request = new SubmitTimesheetRequest(
            DateTime.UtcNow.Date.AddDays(-7),
            new[] { new TimesheetEntryInput(ProjectId, ActivityTagId, 0) });

        var result = await _service.SubmitAsync(UserId, request);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenOverWeeklyCap()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));

        var request = new SubmitTimesheetRequest(
            DateTime.UtcNow.Date.AddDays(-7),
            new[] { new TimesheetEntryInput(ProjectId, ActivityTagId, 60) });

        var result = await _service.SubmitAsync(UserId, request);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("cap");
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenNoAllocation()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));
        _allocations.Setup(a => a.ListActiveForEmployeeInWindowAsync(EmployeeId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        var result = await _service.SubmitAsync(UserId, Request());
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no active allocation");
    }

    [Fact]
    public async Task SubmitAsync_ReturnsFailure_WhenInvalidActivityTag()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));
        _allocations.Setup(a => a.ListActiveForEmployeeInWindowAsync(EmployeeId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Fakes.Allocation(1, EmployeeId, ProjectId, 100, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(30)) });

        var badTag = 999;
        var request = new SubmitTimesheetRequest(
            DateTime.UtcNow.Date.AddDays(-7),
            new[] { new TimesheetEntryInput(ProjectId, badTag, 8) });

        var result = await _service.SubmitAsync(UserId, request);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Activity tag");
    }

    [Fact]
    public async Task SubmitAsync_Succeeds_AndPersists()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));
        _allocations.Setup(a => a.ListActiveForEmployeeInWindowAsync(EmployeeId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Fakes.Allocation(1, EmployeeId, ProjectId, 100, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(30)) });

        var result = await _service.SubmitAsync(UserId, Request());

        result.IsSuccess.Should().BeTrue();
        _timesheets.Verify(t => t.AddAsync(It.IsAny<Timesheet>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ListMineAsync_ReturnsFailure_WhenEmployeeMissing()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync((Employee?)null);

        var result = await _service.ListMineAsync(UserId);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ListMineAsync_ReturnsMappedTimesheets()
    {
        _employees.Setup(e => e.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, UserId));
        _timesheets.Setup(t => t.ListForEmployeeAsync(EmployeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Timesheet
                {
                    Id = 1,
                    EmployeeId = EmployeeId,
                    WeekStartDate = DateTime.UtcNow.Date,
                    TotalHours = 40,
                    Entries = new List<TimesheetEntry>
                    {
                        new() { ProjectId = ProjectId, ActivityTagId = ActivityTagId, HoursWorked = 8 },
                    },
                },
            });

        var result = await _service.ListMineAsync(UserId);
        result.IsSuccess.Should().BeTrue();
        result.Value!.Single().Entries.Single().HoursWorked.Should().Be(8);
    }

    [Fact]
    public async Task ListForManagerAsync_ReturnsMappedRows()
    {
        _timesheets.Setup(t => t.ListForManagerAsync(50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Timesheet
                {
                    Id = 1,
                    EmployeeId = EmployeeId,
                    WeekStartDate = DateTime.UtcNow.Date,
                    Employee = Fakes.Employee(EmployeeId, UserId, managerUserId: 50),
                    Entries = new List<TimesheetEntry>(),
                },
            });

        var result = await _service.ListForManagerAsync(50);
        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(1);
    }

    private static SubmitTimesheetRequest Request() =>
        new(DateTime.UtcNow.Date.AddDays(-7),
            new[] { new TimesheetEntryInput(ProjectId, ActivityTagId, 8) });
}
