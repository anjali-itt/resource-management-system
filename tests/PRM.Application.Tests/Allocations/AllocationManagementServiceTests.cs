using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Allocations;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Allocations;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.Allocations;

public class AllocationManagementServiceTests
{
    private readonly Mock<IAllocationRepository> _allocations = new();
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IProjectRepository> _projects = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly AllocationManagementService _service;

    private const int ManagerUserId = 10;
    private const int EmployeeId = 5;
    private const int ProjectId = 7;

    public AllocationManagementServiceTests()
    {
        _service = new AllocationManagementService(_allocations.Object, _employees.Object, _projects.Object, _uow.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task CreateAsync_RejectsInvalidUtilisation(int utilisation)
    {
        var request = ValidRequest() with { UtilisationPercent = utilisation };
        var result = await _service.CreateAsync(ManagerUserId, request);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_RejectsFromAfterTo()
    {
        var request = ValidRequest() with { FromDate = DateTime.UtcNow.AddDays(10), ToDate = DateTime.UtcNow };
        var result = await _service.CreateAsync(ManagerUserId, request);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_ReturnsFailure_WhenEmployeeMissing()
    {
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync((Employee?)null);

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_ReturnsFailure_WhenEmployeeInactive()
    {
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, 100, active: false));

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_ReturnsFailure_WhenProjectMissing()
    {
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, 100));
        _projects.Setup(p => p.GetByIdAsync(ProjectId, It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_ReturnsFailure_WhenNotProjectManager()
    {
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, 100));
        _projects.Setup(p => p.GetByIdAsync(ProjectId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(ProjectId, managerUserId: 999));

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest());
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("only allocate");
    }

    [Fact]
    public async Task CreateAsync_ReturnsFailure_WhenProjectClosed()
    {
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, 100));
        _projects.Setup(p => p.GetByIdAsync(ProjectId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(ProjectId, ManagerUserId, status: ProjectStatus.COMPLETED));

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_ReturnsFailure_WhenOverAllocated()
    {
        SetupHappyPath();
        _allocations.Setup(a => a.ListActiveForEmployeeInWindowAsync(EmployeeId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                Fakes.Allocation(1, EmployeeId, 999, 80, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(30)),
            });

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest() with { UtilisationPercent = 50 });

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Over-allocation");
    }

    [Fact]
    public async Task CreateAsync_Succeeds_AndFlipsEmployeeToAllocated()
    {
        var employee = Fakes.Employee(EmployeeId, 100, status: EmployeeStatus.BENCH);
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync(employee);
        _projects.Setup(p => p.GetByIdAsync(ProjectId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(ProjectId, ManagerUserId, startDate: DateTime.UtcNow.AddDays(-30), endDate: DateTime.UtcNow.AddDays(30)));
        _allocations.Setup(a => a.ListActiveForEmployeeInWindowAsync(EmployeeId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        var result = await _service.CreateAsync(ManagerUserId, ValidRequest());

        result.IsSuccess.Should().BeTrue();
        employee.Status.Should().Be(EmployeeStatus.ALLOCATED);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ListMyAllocationsAsync_ReturnsFailure_WhenEmployeeMissing()
    {
        _employees.Setup(e => e.GetByUserIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Employee?)null);

        var result = await _service.ListMyAllocationsAsync(1);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ListMyAllocationsAsync_ReturnsMappedItems()
    {
        var employee = Fakes.Employee(EmployeeId, 100);
        _employees.Setup(e => e.GetByUserIdAsync(100, It.IsAny<CancellationToken>())).ReturnsAsync(employee);
        _allocations.Setup(a => a.ListActiveForEmployeeAsync(EmployeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                Fakes.Allocation(1, EmployeeId, ProjectId, 50, DateTime.UtcNow, DateTime.UtcNow.AddDays(30)),
            });

        var result = await _service.ListMyAllocationsAsync(100);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetResourceDashboardAsync_ReturnsRows()
    {
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.Employee(EmployeeId, 100) });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                Fakes.Allocation(1, EmployeeId, ProjectId, 60, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(10)),
            });

        var result = await _service.GetResourceDashboardAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Single().CurrentUtilisationPercent.Should().Be(60);
    }

    private void SetupHappyPath()
    {
        _employees.Setup(e => e.GetByIdAsync(EmployeeId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Employee(EmployeeId, 100));
        _projects.Setup(p => p.GetByIdAsync(ProjectId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(ProjectId, ManagerUserId, startDate: DateTime.UtcNow.AddDays(-30), endDate: DateTime.UtcNow.AddDays(30)));
    }

    private static CreateAllocationRequest ValidRequest() =>
        new(EmployeeId, ProjectId, UtilisationPercent: 50, FromDate: DateTime.UtcNow.AddDays(-1), ToDate: DateTime.UtcNow.AddDays(20));
}
