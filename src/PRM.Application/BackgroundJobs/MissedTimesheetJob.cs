using PRM.Application.Abstractions.Persistence;
using PRM.Application.Email;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.BackgroundJobs;

public sealed class MissedTimesheetJob : IBackgroundJob
{
    private const int MaxReminders = 3;

    private readonly IEmployeeRepository _employees;
    private readonly ITimesheetRepository _timesheets;
    private readonly ISystemConfigRepository _systemConfig;
    private readonly IEmailSender _email;
    private readonly IUnitOfWork _unitOfWork;

    public MissedTimesheetJob(
        IEmployeeRepository employees,
        ITimesheetRepository timesheets,
        ISystemConfigRepository systemConfig,
        IEmailSender email,
        IUnitOfWork unitOfWork)
    {
        _employees = employees;
        _timesheets = timesheets;
        _systemConfig = systemConfig;
        _email = email;
        _unitOfWork = unitOfWork;
    }

    public string Name => nameof(MissedTimesheetJob);

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var config = await _systemConfig.GetAsync(cancellationToken);
        if (config is null) return;

        var today = DateTime.UtcNow.Date;
        await DetectMissingAsync(today, config.TimesheetDeadlineDayOfWeek, cancellationToken);

        if (!IsWorkingDay(today)) return;

        await ProgressStateMachineAsync(today, cancellationToken);
    }

    private async Task DetectMissingAsync(DateTime today, DayOfWeek deadlineDay, CancellationToken cancellationToken)
    {
        if (!IsDeadlinePassed(today, deadlineDay)) return;

        var lastWeekStart = StartOfPreviousWeek(today);
        var activeEmployees = (await _employees.ListAllAsync(cancellationToken)).Where(e => e.IsActive).ToList();
        if (activeEmployees.Count == 0) return;

        var added = false;
        var now = DateTime.UtcNow;
        foreach (var employee in activeEmployees)
        {
            var existing = await _timesheets.GetByEmployeeAndWeekAsync(employee.Id, lastWeekStart, cancellationToken);
            if (existing is not null) continue;

            await _timesheets.AddAsync(new Timesheet
            {
                EmployeeId = employee.Id,
                WeekStartDate = lastWeekStart,
                Status = TimesheetStatus.MISSED,
                TotalHours = 0,
                SubmittedAt = now,
                ReminderCount = 0,
                LastReminderAt = null,
                CreatedAt = now,
                UpdatedAt = now,
            }, cancellationToken);
            added = true;
        }

        if (added) await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ProgressStateMachineAsync(DateTime today, CancellationToken cancellationToken)
    {
        var pending = await _timesheets.ListPendingMissedAsync(cancellationToken);
        if (pending.Count == 0) return;

        var advanced = false;
        var now = DateTime.UtcNow;

        foreach (var timesheet in pending)
        {
            if (timesheet.LastReminderAt is DateTime last && last.Date >= today)
                continue;

            var employee = timesheet.Employee;
            if (employee is null || employee.User is null) continue;

            switch (timesheet.ReminderCount)
            {
                case 0:
                    await SendReminderAsync(employee, timesheet, ReminderKind.First, cancellationToken);
                    timesheet.ReminderCount = 1;
                    break;
                case 1:
                    await SendReminderAsync(employee, timesheet, ReminderKind.Second, cancellationToken);
                    timesheet.ReminderCount = 2;
                    break;
                case 2:
                    await FreezeAndNotifyAsync(employee, timesheet, now, cancellationToken);
                    timesheet.ReminderCount = 3;
                    break;
                default:
                    continue;
            }

            timesheet.LastReminderAt = now;
            timesheet.UpdatedAt = now;
            _timesheets.Update(timesheet);
            advanced = true;
        }

        if (advanced) await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task SendReminderAsync(Employee employee, Timesheet timesheet, ReminderKind kind, CancellationToken cancellationToken)
    {
        var toEmail = employee.User?.Email;
        if (string.IsNullOrWhiteSpace(toEmail)) return;

        var (subject, body) = kind switch
        {
            ReminderKind.First => (
                $"PRM: Please submit your timesheet for week starting {timesheet.WeekStartDate:yyyy-MM-dd}",
                $"Hi {employee.User!.FullName},\n\nYour timesheet for the week starting {timesheet.WeekStartDate:yyyy-MM-dd} has not been submitted yet. Please submit it as soon as possible to stay in good standing.\n\n— PRM System"),
            ReminderKind.Second => (
                $"PRM: Second reminder — timesheet for week starting {timesheet.WeekStartDate:yyyy-MM-dd} still pending",
                $"Hi {employee.User!.FullName},\n\nThis is the second reminder that your timesheet for the week starting {timesheet.WeekStartDate:yyyy-MM-dd} is still pending. If it is not submitted before the next check, your submission access will be temporarily frozen.\n\n— PRM System"),
            _ => (string.Empty, string.Empty),
        };

        await _email.SendAsync(new EmailMessage(toEmail, subject, body), cancellationToken);
    }

    private async Task FreezeAndNotifyAsync(Employee employee, Timesheet timesheet, DateTime now, CancellationToken cancellationToken)
    {
        employee.TimesheetSubmissionFrozen = true;
        employee.TimesheetFrozenAt = now;
        employee.UpdatedAt = now;
        _employees.Update(employee);

        var employeeEmail = employee.User?.Email;
        if (!string.IsNullOrWhiteSpace(employeeEmail))
        {
            var subject = $"PRM: Timesheet submission access frozen";
            var body =
                $"Hi {employee.User!.FullName},\n\nAfter two reminders, your timesheet for the week starting {timesheet.WeekStartDate:yyyy-MM-dd} was still not submitted. Your timesheet submission access has been temporarily frozen. You can still log in and view your records, but you cannot create, update, or submit entries.\n\nPlease contact your reporting manager to restore access.\n\n— PRM System";
            await _email.SendAsync(new EmailMessage(employeeEmail, subject, body), cancellationToken);
        }

        var managerEmail = employee.Manager?.Email;
        if (!string.IsNullOrWhiteSpace(managerEmail))
        {
            var subject = $"PRM: {employee.User!.FullName} — timesheet access frozen";
            var body =
                $"Hi {employee.Manager!.FullName},\n\n{employee.User!.FullName} (Employee #{employee.Id}) did not submit a timesheet for the week starting {timesheet.WeekStartDate:yyyy-MM-dd} after two reminders. Their submission access has been frozen.\n\nOnce the issue has been reviewed, you can restore access from the Manager Menu -> Restore Timesheet Access.\n\n— PRM System";
            await _email.SendAsync(new EmailMessage(managerEmail, subject, body), cancellationToken);
        }
    }

    private static bool IsWorkingDay(DateTime date) =>
        date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;

    private static bool IsDeadlinePassed(DateTime today, DayOfWeek deadlineDay)
    {
        var todayOffset = DaysFromMonday(today.DayOfWeek);
        var deadlineOffset = DaysFromMonday(deadlineDay);
        return todayOffset >= deadlineOffset;
    }

    private static DateTime StartOfPreviousWeek(DateTime today)
    {
        var thisMonday = today.AddDays(-DaysFromMonday(today.DayOfWeek));
        return thisMonday.AddDays(-7);
    }

    private static int DaysFromMonday(DayOfWeek day) =>
        day == DayOfWeek.Sunday ? 6 : (int)day - 1;

    private enum ReminderKind { First, Second }
}
