using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Abstractions.Security;
using PRM.Application.Authentication;
using PRM.Application.Tests.TestData;
using Xunit;

namespace PRM.Application.Tests.Authentication;

public class AuthenticationServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly AuthenticationService _service;

    public AuthenticationServiceTests()
    {
        _service = new AuthenticationService(_users.Object, _hasher.Object, _uow.Object);
    }

    [Theory]
    [InlineData("", "pw")]
    [InlineData("user", "")]
    [InlineData("   ", "pw")]
    public async Task LoginAsync_RejectsEmptyInputs(string username, string password)
    {
        var result = await _service.LoginAsync(username, password);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_ReturnsInvalidCredentials_WhenUserNotFound()
    {
        _users.Setup(u => u.GetByUsernameAsync("bob", It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.User?)null);

        var result = await _service.LoginAsync("bob", "pw");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid");
    }

    [Fact]
    public async Task LoginAsync_ReturnsInvalidCredentials_WhenUserInactive()
    {
        _users.Setup(u => u.GetByUsernameAsync("bob", It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.EmployeeUser(1, active: false));

        var result = await _service.LoginAsync("bob", "pw");

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_ReturnsInvalidCredentials_WhenPasswordWrong()
    {
        _users.Setup(u => u.GetByUsernameAsync("bob", It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.EmployeeUser(1));
        _hasher.Setup(h => h.Verify("pw", It.IsAny<string>())).Returns(false);

        var result = await _service.LoginAsync("bob", "pw");

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_Succeeds_AndCarriesForcePasswordChangeFlag()
    {
        var user = Fakes.EmployeeUser(1);
        user.ForcePasswordChange = true;
        _users.Setup(u => u.GetByUsernameAsync("bob", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("pw", It.IsAny<string>())).Returns(true);

        var result = await _service.LoginAsync("bob", "pw");

        result.IsSuccess.Should().BeTrue();
        result.Value!.ForcePasswordChange.Should().BeTrue();
    }

    [Fact]
    public async Task ChangePasswordAsync_RejectsPolicyViolation()
    {
        var result = await _service.ChangePasswordAsync(userId: 1, newPassword: "weak");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ChangePasswordAsync_ReturnsFailure_WhenUserMissing()
    {
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.User?)null);

        var result = await _service.ChangePasswordAsync(1, "Strong123");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ChangePasswordAsync_ResetsForceFlag_AndPersists()
    {
        var user = Fakes.EmployeeUser(1);
        user.ForcePasswordChange = true;
        _users.Setup(u => u.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Hash("Strong123")).Returns("hashed");

        var result = await _service.ChangePasswordAsync(1, "Strong123");

        result.IsSuccess.Should().BeTrue();
        user.PasswordHash.Should().Be("hashed");
        user.ForcePasswordChange.Should().BeFalse();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
