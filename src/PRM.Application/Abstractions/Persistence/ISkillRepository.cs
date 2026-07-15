using PRM.Domain.Entities;

namespace PRM.Application.Abstractions.Persistence;

public interface ISkillRepository
{
    Task<Skill?> FindByNameAsync(string name, CancellationToken cancellationToken = default);
    Task AddAsync(Skill skill, CancellationToken cancellationToken = default);
}
