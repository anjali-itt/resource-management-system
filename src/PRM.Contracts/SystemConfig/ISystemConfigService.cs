using PRM.Contracts.Common;

namespace PRM.Contracts.SystemConfig;

public interface ISystemConfigService
{
    Task<Result<SystemConfigDto>> GetAsync(CancellationToken cancellationToken = default);
    Task<Result<SystemConfigDto>> UpdateAsync(UpdateSystemConfigRequest request, CancellationToken cancellationToken = default);
}
