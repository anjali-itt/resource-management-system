using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Abstractions.Security;
using PRM.Application.Users;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Users;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.Users;

public class UserManagementServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly UserManagementService _service;

    public UserManagementServiceTests()
    {
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
        _service = new UserManagementService(_users.Object, _employees.Object, _hasher.Object, _uow.Object);
    }

    [Theory]
    [InlineData("", "bob@example.com", "bob", "Strong123", "Full name")]
    [InlineData("Bob", "", "bob", "Strong123", "Email is required")]
    [InlineData("Bob", "not-email", "bob", "Strong123", "Email format")]
    [InlineData("Bob", "bob@example.com", "", "Strong123", "Username")]
    [InlineData("Bob", "bob@example.com", "bob", "weak", "Password")]
    public async Task CreateAsync_ValidatesInputs(string name, string email, string username, string password, string errorFragment)
    {
        var request = new CreateUserRequest(name, email, username, password, UserRole.Employee);
        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain(errorFragment);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateUsername()
    {
        _users.Setup(u => u.ExistsByUsernameAsync("bob", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _service.CreateAsync(new CreateUserRequest("Bob", "bob@example.com", "bob", "Strong123", UserRole.Employee));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already taken");
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateEmail()
    {
        _users.Setup(u => u.ExistsByEmailAsync("bob@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _service.CreateAsync(new CreateUserRequest("Bob", "bob@example.com", "bob", "Strong123", UserRole.Employee));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("registered");
    }

    [Fact]
    public async Task CreateAsync_CreatesEmployee_WhenRoleEmployee()
    {
        var result = await _service.CreateAsync(new CreateUserRequest("Bob", "bob@example.com", "bob", "Strong123", UserRole.Employee));

        result.IsSuccess.Should().BeTrue();
        _employees.Verify(e => e.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_SkipsEmployeeProfile_ForManagerRole()
    {
        var result = await _service.CreateAsync(new CreateUserRequest("Manager", "m@example.com", "m", "Strong123", UserRole.Manager));

        result.IsSuccess.Should().BeTrue();
        _employees.Verify(e => e.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_RejectsWeakPassword()
    {
        var result = await _service.ResetPasswordAsync(1, "weak");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ResetPasswordAsync_ReturnsFailure_WhenUserMissing()
    {
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var result = await _service.ResetPasswordAsync(1, "Strong123");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ResetPasswordAsync_ForcesPasswordChange_OnSuccess()
    {
        var user = Fakes.EmployeeUser(1);
        user.ForcePasswordChange = false;
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _service.ResetPasswordAsync(1, "Strong123");

        result.IsSuccess.Should().BeTrue();
        user.ForcePasswordChange.Should().BeTrue();
    }

    [Fact]
    public async Task DeactivateAsync_FailsIfAlreadyInactive()
    {
        var user = Fakes.EmployeeUser(1, active: false);
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _service.DeactivateAsync(1);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task DeactivateAsync_SyncsEmployeeFlag()
    {
        var user = Fakes.EmployeeUser(1, active: true);
        var employee = Fakes.Employee(10, 1);
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _employees.Setup(e => e.GetByUserIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(employee);

        var result = await _service.DeactivateAsync(1);

        result.IsSuccess.Should().BeTrue();
        user.IsActive.Should().BeFalse();
        employee.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task ReactivateAsync_FailsIfAlreadyActive()
    {
        var user = Fakes.EmployeeUser(1, active: true);
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _service.ReactivateAsync(1);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ListAsync_ReturnsMappedItems()
    {
        _users.Setup(u => u.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.EmployeeUser(1) });

        var result = await _service.ListAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(1);
    }

    [Fact]
    public async Task FindAsync_ByUsername_ReturnsUser()
    {
        _users.Setup(u => u.GetByUsernameAsync("bob", It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.EmployeeUser(1));

        var result = await _service.FindAsync("bob");

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task FindAsync_ById_ReturnsUser()
    {
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.EmployeeUser(1));

        var result = await _service.FindAsync("1");

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task FindAsync_Rejects_EmptyInput()
    {
        var result = await _service.FindAsync("   ");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task FindAsync_ReturnsFailure_WhenNotFound()
    {
        _users.Setup(u => u.GetByUsernameAsync("nobody", It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var result = await _service.FindAsync("nobody");
        result.IsSuccess.Should().BeFalse();
    }
}
