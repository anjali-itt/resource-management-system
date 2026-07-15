using FluentAssertions;
using Moq;
using PRM.Application.BackgroundJobs;
using PRM.Application.Projects.Health;
using PRM.Contracts.Common;
using Xunit;

namespace PRM.Application.Tests.BackgroundJobs;

public class ProjectHealthJobTests
{
    [Fact]
    public async Task RunAsync_DelegatesToHealthService()
    {
        var service = new Mock<IProjectHealthService>();
        service.Setup(s => s.RecomputeAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<int>.Success(3));

        var job = new ProjectHealthJob(service.Object);
        await job.RunAsync();

        service.Verify(s => s.RecomputeAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        job.Name.Should().NotBeNullOrEmpty();
    }
}
