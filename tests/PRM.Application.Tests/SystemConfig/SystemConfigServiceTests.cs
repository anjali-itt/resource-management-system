using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.SystemConfig;
using PRM.Application.Tests.TestData;
using PRM.Contracts.SystemConfig;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.SystemConfig;

public class SystemConfigServiceTests
{
    private readonly Mock<ISystemConfigRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly SystemConfigService _service;

    public SystemConfigServiceTests()
    {
        _service = new SystemConfigService(_repository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task GetAsync_ReturnsFailure_WhenConfigMissing()
    {
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.SystemConfiguration?)null);

        var result = await _service.GetAsync();

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("not been initialised");
    }

    [Fact]
    public async Task GetAsync_ReturnsDto_WhenConfigExists()
    {
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.GetAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.AllocationCapPercent.Should().Be(100);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(201)]
    public async Task UpdateAsync_RejectsInvalidAllocationCap(int cap)
    {
        var request = ValidRequest() with { AllocationCapPercent = cap };
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Allocation cap");
    }

    [Fact]
    public async Task UpdateAsync_RejectsInvalidDayOfWeek()
    {
        var request = ValidRequest() with { TimesheetDeadlineDayOfWeek = (DayOfWeek)99 };
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("day of week");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task UpdateAsync_RejectsInvalidAmberThreshold(int amber)
    {
        var request = ValidRequest() with { ProjectHealthAmberThresholdPercent = amber };
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Amber threshold");
    }

    [Fact]
    public async Task UpdateAsync_RejectsRedAboveAmber()
    {
        var request = ValidRequest() with { ProjectHealthAmberThresholdPercent = 40, ProjectHealthRedThresholdPercent = 50 };
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Red threshold");
    }

    [Fact]
    public async Task UpdateAsync_RejectsMissingEndpoint_WhenProviderIsNotNone()
    {
        var request = ValidRequest() with { LlmProvider = LlmProvider.OLLAMA_GEMMA, LlmEndpoint = "", LlmModel = "gemma" };
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("endpoint");
    }

    [Fact]
    public async Task UpdateAsync_RejectsMissingModel_WhenProviderIsNotNone()
    {
        var request = ValidRequest() with { LlmProvider = LlmProvider.OLLAMA_GEMMA, LlmEndpoint = "http://x", LlmModel = "" };
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());

        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("model");
    }

    [Fact]
    public async Task UpdateAsync_Persists_WhenValid()
    {
        var config = Fakes.SystemConfig();
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(config);

        var request = ValidRequest() with { AllocationCapPercent = 120 };
        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AllocationCapPercent.Should().Be(120);
        _repository.Verify(r => r.Update(config), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFailure_WhenConfigMissing()
    {
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.SystemConfiguration?)null);

        var result = await _service.UpdateAsync(ValidRequest());

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_PersistsApiKey_WhenProvided()
    {
        var config = Fakes.SystemConfig();
        _repository.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(config);

        var request = ValidRequest() with
        {
            LlmProvider = LlmProvider.OLLAMA_GEMMA,
            LlmEndpoint = "http://reviewer.example",
            LlmModel = "gemma3:12b-it-q8_0",
            LlmApiKey = "topsecretkey12345",
        };
        var result = await _service.UpdateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.LlmApiKey.Should().Be("topsecretkey12345");
    }

    private static UpdateSystemConfigRequest ValidRequest() =>
        new(100, DayOfWeek.Monday, 70, 40, LlmProvider.NONE, string.Empty, string.Empty, string.Empty);
}
