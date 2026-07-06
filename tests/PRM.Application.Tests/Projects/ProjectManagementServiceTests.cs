using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Projects;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Projects;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.Projects;

public class ProjectManagementServiceTests
{
    private readonly Mock<IProjectRepository> _projects = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly ProjectManagementService _service;

    private const int ManagerUserId = 10;

    public ProjectManagementServiceTests()
    {
        _users.Setup(u => u.GetByIdAsync(ManagerUserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.ManagerUser(ManagerUserId));
        _service = new ProjectManagementService(_projects.Object, _users.Object, _uow.Object);
    }

    [Fact]
    public async Task CreateAsync_RejectsBlankName()
    {
        var result = await _service.CreateAsync(ValidRequest() with { Name = "" });
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_RejectsStartAfterEnd()
    {
        var request = ValidRequest() with
        {
            StartDate = DateTime.UtcNow.AddDays(10),
            EndDate = DateTime.UtcNow,
        };
        var result = await _service.CreateAsync(request);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_RejectsNegativeStoryPoints()
    {
        var result = await _service.CreateAsync(ValidRequest() with { TotalStoryPoints = -1 });
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingManager()
    {
        _users.Setup(u => u.GetByIdAsync(ManagerUserId, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        var result = await _service.CreateAsync(ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_RejectsNonManagerUser()
    {
        _users.Setup(u => u.GetByIdAsync(ManagerUserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.EmployeeUser(ManagerUserId));
        var result = await _service.CreateAsync(ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_RejectsInactiveManager()
    {
        _users.Setup(u => u.GetByIdAsync(ManagerUserId, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.ManagerUser(ManagerUserId, active: false));
        var result = await _service.CreateAsync(ValidRequest());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAsync_Succeeds()
    {
        var result = await _service.CreateAsync(ValidRequest());
        result.IsSuccess.Should().BeTrue();
        _projects.Verify(p => p.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ListAsync_MapsHealthIntoItem()
    {
        _projects.Setup(p => p.ListAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Fakes.Project(1, ManagerUserId, health: ProjectHealth.ATTENTION) });

        var result = await _service.ListAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Single().Health.Should().Be(ProjectHealth.ATTENTION);
    }

    [Fact]
    public async Task ListForManagerAsync_FiltersByManager()
    {
        _projects.Setup(p => p.ListByManagerAsync(ManagerUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Fakes.Project(1, ManagerUserId) });

        var result = await _service.ListForManagerAsync(ManagerUserId);
        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsFailure_WhenMissing()
    {
        _projects.Setup(p => p.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);
        var result = await _service.GetByIdAsync(99);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDetail()
    {
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, ManagerUserId));
        var result = await _service.GetByIdAsync(1);
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFailure_WhenMissing()
    {
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);
        var result = await _service.UpdateAsync(1, ValidUpdate());
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_Succeeds()
    {
        var project = Fakes.Project(1, ManagerUserId);
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var result = await _service.UpdateAsync(1, ValidUpdate());

        result.IsSuccess.Should().BeTrue();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static CreateProjectRequest ValidRequest() => new(
        Name: "New Project",
        Description: "desc",
        StartDate: DateTime.UtcNow.AddDays(-10),
        EndDate: DateTime.UtcNow.AddDays(30),
        Status: ProjectStatus.ACTIVE,
        ManagerUserId: ManagerUserId,
        TotalStoryPoints: 100);

    private static UpdateProjectRequest ValidUpdate() => new(
        Name: "Updated",
        Description: "desc",
        StartDate: DateTime.UtcNow.AddDays(-10),
        EndDate: DateTime.UtcNow.AddDays(30),
        Status: ProjectStatus.ACTIVE,
        ManagerUserId: ManagerUserId,
        TotalStoryPoints: 100);
}
