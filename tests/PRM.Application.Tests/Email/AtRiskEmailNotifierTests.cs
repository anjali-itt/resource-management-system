using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Email;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;
using PRM.Domain.Entities;
using Xunit;

namespace PRM.Application.Tests.Email;

public class AtRiskEmailNotifierTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IAiRiskSummaryService> _riskSummary = new();
    private readonly Mock<IAiSkillMatcherService> _skillMatcher = new();
    private readonly Mock<IEmailSender> _email = new();
    private readonly AtRiskEmailNotifier _notifier;

    public AtRiskEmailNotifierTests()
    {
        _email.Setup(e => e.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success());
        _riskSummary.Setup(s => s.GenerateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<RiskSummaryDto>.Success(new RiskSummaryDto(1, "P", "Summary text.", false, DateTime.UtcNow)));
        _skillMatcher.Setup(s => s.MatchAsync(It.IsAny<SkillMatchRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SkillMatchResponse>.Success(new SkillMatchResponse("q", "n", false, Array.Empty<SkillMatchCandidate>(), DateTime.UtcNow)));

        _notifier = new AtRiskEmailNotifier(_users.Object, _riskSummary.Object, _skillMatcher.Object, _email.Object);
    }

    [Fact]
    public async Task NotifyAsync_SkipsWhenManagerNotFound()
    {
        _users.Setup(u => u.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        await _notifier.NotifyAsync(Fakes.Project(1, managerUserId: 10));

        _email.Verify(e => e.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task NotifyAsync_SendsEmail_WithAiSummaryAndSuggestions()
    {
        var manager = Fakes.ManagerUser(10);
        _users.Setup(u => u.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(manager);
        _skillMatcher.Setup(s => s.MatchAsync(It.IsAny<SkillMatchRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SkillMatchResponse>.Success(new SkillMatchResponse(
                "q", "n", false,
                new[] { new SkillMatchCandidate(2, "Bob", "Eng", 0, new[] { "Java" }, new[] { "Java" }, 100, "match") },
                DateTime.UtcNow)));

        await _notifier.NotifyAsync(Fakes.Project(1, managerUserId: 10));

        _email.Verify(
            e => e.SendAsync(It.Is<EmailMessage>(m => m.ToAddress == manager.Email && m.Subject.Contains("AT RISK") && m.Body.Contains("Bob")),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task NotifyAsync_StillSendsEmail_WhenSummaryUnavailable()
    {
        var manager = Fakes.ManagerUser(10);
        _users.Setup(u => u.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(manager);
        _riskSummary.Setup(s => s.GenerateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<RiskSummaryDto>.Failure("no llm"));

        await _notifier.NotifyAsync(Fakes.Project(1, managerUserId: 10));

        _email.Verify(
            e => e.SendAsync(It.Is<EmailMessage>(m => m.Body.Contains("unavailable")), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
