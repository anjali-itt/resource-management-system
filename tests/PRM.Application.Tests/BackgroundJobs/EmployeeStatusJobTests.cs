using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.BackgroundJobs;
using PRM.Application.Tests.TestData;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.BackgroundJobs;

public class EmployeeStatusJobTests
{
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IAllocationRepository> _allocations = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private EmployeeStatusJob BuildJob() => new(_employees.Object, _allocations.Object, _uow.Object);

    [Fact]
    public async Task RunAsync_NoOp_WhenNoActiveEmployees()
    {
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Employee>());

        await BuildJob().RunAsync();

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RunAsync_FlipsBenchToAllocated_WhenActiveAllocationExists()
    {
        var employee = Fakes.Employee(1, 101, status: EmployeeStatus.BENCH);
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Fakes.Allocation(1, 1, 7, 50, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(30)) });

        await BuildJob().RunAsync();

        employee.Status.Should().Be(EmployeeStatus.ALLOCATED);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAsync_FlipsAllocatedToBench_WhenNoCurrentAllocation()
    {
        var employee = Fakes.Employee(1, 101, status: EmployeeStatus.ALLOCATED);
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        await BuildJob().RunAsync();

        employee.Status.Should().Be(EmployeeStatus.BENCH);
    }

    [Fact]
    public async Task RunAsync_NoSave_WhenAlreadyCorrect()
    {
        var employee = Fakes.Employee(1, 101, status: EmployeeStatus.BENCH);
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        await BuildJob().RunAsync();

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void Name_IsNonEmpty()
    {
        BuildJob().Name.Should().NotBeNullOrEmpty();
    }
}
