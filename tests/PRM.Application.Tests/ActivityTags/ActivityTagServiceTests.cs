using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.ActivityTags;
using PRM.Domain.Entities;
using Xunit;

namespace PRM.Application.Tests.ActivityTags;

public class ActivityTagServiceTests
{
    [Fact]
    public async Task ListAsync_ReturnsMappedItems()
    {
        var repo = new Mock<IActivityTagRepository>();
        repo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new ActivityTag { Id = 1, Name = "Development" },
                new ActivityTag { Id = 2, Name = "Meetings" },
            });
        var service = new ActivityTagService(repo.Object);

        var result = await service.ListAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(2);
        result.Value![0].Name.Should().Be("Development");
    }

    [Fact]
    public async Task ListAsync_ReturnsEmpty_WhenNoTags()
    {
        var repo = new Mock<IActivityTagRepository>();
        repo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<ActivityTag>());
        var service = new ActivityTagService(repo.Object);

        var result = await service.ListAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().BeEmpty();
    }
}
