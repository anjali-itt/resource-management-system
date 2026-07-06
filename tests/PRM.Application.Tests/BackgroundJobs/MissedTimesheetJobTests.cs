using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.BackgroundJobs;
using PRM.Application.Email;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Common;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.BackgroundJobs;

public class MissedTimesheetJobTests
{
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<ITimesheetRepository> _timesheets = new();
    private readonly Mock<ISystemConfigRepository> _systemConfig = new();
    private readonly Mock<IEmailSender> _email = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    public MissedTimesheetJobTests()
    {
        _email.Setup(e => e.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success());
        _timesheets.Setup(t => t.ListPendingMissedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Timesheet>());
    }

    private MissedTimesheetJob BuildJob() =>
        new(_employees.Object, _timesheets.Object, _systemConfig.Object, _email.Object, _uow.Object);

    [Fact]
    public async Task RunAsync_NoOp_WhenConfigMissing()
    {
        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.SystemConfiguration?)null);

        await BuildJob().RunAsync();

        _timesheets.Verify(t => t.AddAsync(It.IsAny<Timesheet>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RunAsync_CreatesMissedRow_WhenNoTimesheet()
    {
        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig(deadlineDay: DayOfWeek.Monday));
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.Employee(1, 101) });
        _timesheets.Setup(t => t.GetByEmployeeAndWeekAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync((Timesheet?)null);

        await BuildJob().RunAsync();

        _timesheets.Verify(
            t => t.AddAsync(It.Is<Timesheet>(x => x.Status == TimesheetStatus.MISSED && x.ReminderCount == 0), It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task RunAsync_SkipsFlag_WhenTimesheetExists()
    {
        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig(deadlineDay: DayOfWeek.Monday));
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.Employee(1, 101) });
        _timesheets.Setup(t => t.GetByEmployeeAndWeekAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Timesheet { Status = TimesheetStatus.SUBMITTED });

        await BuildJob().RunAsync();

        _timesheets.Verify(t => t.AddAsync(It.IsAny<Timesheet>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ProgressStateMachine_SendsReminder1_AndAdvancesCount()
    {
        if (!IsTodayWorkingDay()) return;

        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig(deadlineDay: DayOfWeek.Sunday));
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Employee>());

        var employee = Fakes.Employee(1, 101);
        var timesheet = new Timesheet
        {
            EmployeeId = 1,
            WeekStartDate = DateTime.UtcNow.Date.AddDays(-14),
            Status = TimesheetStatus.MISSED,
            ReminderCount = 0,
            LastReminderAt = null,
            Employee = employee,
        };
        _timesheets.Setup(t => t.ListPendingMissedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { timesheet });

        await BuildJob().RunAsync();

        timesheet.ReminderCount.Should().Be(1);
        _email.Verify(e => e.SendAsync(It.Is<EmailMessage>(m => m.Subject.Contains("Please submit")), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ProgressStateMachine_SendsReminder2_WhenCountIsOne()
    {
        if (!IsTodayWorkingDay()) return;

        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig(deadlineDay: DayOfWeek.Sunday));
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Employee>());

        var employee = Fakes.Employee(1, 101);
        var timesheet = new Timesheet
        {
            EmployeeId = 1,
            WeekStartDate = DateTime.UtcNow.Date.AddDays(-14),
            Status = TimesheetStatus.MISSED,
            ReminderCount = 1,
            LastReminderAt = DateTime.UtcNow.Date.AddDays(-1),
            Employee = employee,
        };
        _timesheets.Setup(t => t.ListPendingMissedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { timesheet });

        await BuildJob().RunAsync();

        timesheet.ReminderCount.Should().Be(2);
        _email.Verify(e => e.SendAsync(It.Is<EmailMessage>(m => m.Subject.Contains("Second reminder")), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ProgressStateMachine_FreezesEmployee_AndSendsTwoEmails_WhenCountIsTwo()
    {
        if (!IsTodayWorkingDay()) return;

        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig(deadlineDay: DayOfWeek.Sunday));
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Employee>());

        var employee = Fakes.Employee(1, 101);
        employee.Manager = Fakes.ManagerUser(50);
        var timesheet = new Timesheet
        {
            EmployeeId = 1,
            WeekStartDate = DateTime.UtcNow.Date.AddDays(-14),
            Status = TimesheetStatus.MISSED,
            ReminderCount = 2,
            LastReminderAt = DateTime.UtcNow.Date.AddDays(-1),
            Employee = employee,
        };
        _timesheets.Setup(t => t.ListPendingMissedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { timesheet });

        await BuildJob().RunAsync();

        timesheet.ReminderCount.Should().Be(3);
        employee.TimesheetSubmissionFrozen.Should().BeTrue();
        employee.TimesheetFrozenAt.Should().NotBeNull();
        _email.Verify(e => e.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task ProgressStateMachine_SkipsSameDayDoubleSend()
    {
        if (!IsTodayWorkingDay()) return;

        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig(deadlineDay: DayOfWeek.Sunday));
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Employee>());

        var employee = Fakes.Employee(1, 101);
        var timesheet = new Timesheet
        {
            EmployeeId = 1,
            WeekStartDate = DateTime.UtcNow.Date.AddDays(-14),
            Status = TimesheetStatus.MISSED,
            ReminderCount = 1,
            LastReminderAt = DateTime.UtcNow,
            Employee = employee,
        };
        _timesheets.Setup(t => t.ListPendingMissedAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { timesheet });

        await BuildJob().RunAsync();

        timesheet.ReminderCount.Should().Be(1);
        _email.Verify(e => e.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static bool IsTodayWorkingDay() =>
        DateTime.UtcNow.DayOfWeek != DayOfWeek.Saturday && DateTime.UtcNow.DayOfWeek != DayOfWeek.Sunday;
}
