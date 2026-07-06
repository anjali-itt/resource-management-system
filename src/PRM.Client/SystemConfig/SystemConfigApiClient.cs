using System.Net.Http.Json;
using PRM.Client.Http;
using PRM.Contracts.Common;
using PRM.Contracts.SystemConfig;

namespace PRM.Client.SystemConfig;

internal sealed class SystemConfigApiClient : ISystemConfigService
{
    private const string BasePath = "/api/system-config";

    private readonly HttpClient _http;

    public SystemConfigApiClient(HttpClient http) => _http = http;

    public async Task<Result<SystemConfigDto>> GetAsync(CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"{BasePath}/", cancellationToken);
        return await response.ToResultAsync<SystemConfigDto>(cancellationToken);
    }

    public async Task<Result<SystemConfigDto>> UpdateAsync(
        UpdateSystemConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"{BasePath}/", request, cancellationToken);
        return await response.ToResultAsync<SystemConfigDto>(cancellationToken);
    }
}
