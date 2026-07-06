using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Employees;
using PRM.Application.Tests.TestData;
using PRM.Domain.Entities;
using Xunit;

namespace PRM.Application.Tests.Employees;

public class EmployeeManagementServiceTests
{
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly EmployeeManagementService _service;

    public EmployeeManagementServiceTests()
    {
        _service = new EmployeeManagementService(_employees.Object, _users.Object, _uow.Object);
    }

    [Fact]
    public async Task RestoreTimesheetAccessAsync_FailsWhenEmployeeMissing()
    {
        _employees.Setup(e => e.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Employee?)null);
        var result = await _service.RestoreTimesheetAccessAsync(1, requestingUserId: 10, isAdmin: false);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task RestoreTimesheetAccessAsync_FailsForNonManagerRequester()
    {
        var employee = Fakes.Employee(1, 101, managerUserId: 50);
        employee.TimesheetSubmissionFrozen = true;
        _employees.Setup(e => e.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(employee);

        var result = await _service.RestoreTimesheetAccessAsync(1, requestingUserId: 999, isAdmin: false);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("reporting manager");
    }

    [Fact]
    public async Task RestoreTimesheetAccessAsync_FailsIfNotFrozen()
    {
        var employee = Fakes.Employee(1, 101, managerUserId: 50);
        employee.TimesheetSubmissionFrozen = false;
        _employees.Setup(e => e.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(employee);

        var result = await _service.RestoreTimesheetAccessAsync(1, requestingUserId: 50, isAdmin: false);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task RestoreTimesheetAccessAsync_SucceedsForManager()
    {
        var employee = Fakes.Employee(1, 101, managerUserId: 50);
        employee.TimesheetSubmissionFrozen = true;
        employee.TimesheetFrozenAt = DateTime.UtcNow.AddDays(-2);
        _employees.Setup(e => e.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(employee);

        var result = await _service.RestoreTimesheetAccessAsync(1, requestingUserId: 50, isAdmin: false);

        result.IsSuccess.Should().BeTrue();
        employee.TimesheetSubmissionFrozen.Should().BeFalse();
        employee.TimesheetFrozenAt.Should().BeNull();
    }

    [Fact]
    public async Task RestoreTimesheetAccessAsync_SucceedsForAdmin()
    {
        var employee = Fakes.Employee(1, 101, managerUserId: 50);
        employee.TimesheetSubmissionFrozen = true;
        _employees.Setup(e => e.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(employee);

        var result = await _service.RestoreTimesheetAccessAsync(1, requestingUserId: 999, isAdmin: true);
        result.IsSuccess.Should().BeTrue();
    }
}
