using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Common;
using PRM.Contracts.SystemConfig;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.SystemConfig;

public sealed class SystemConfigService : ISystemConfigService
{
    private const int MinAllocationCapPercent = 1;
    private const int MaxAllocationCapPercent = 200;
    private const int MinThresholdPercent = 1;
    private const int MaxThresholdPercent = 99;
    private const int MaxLlmEndpointLength = 255;
    private const int MaxLlmModelLength = 100;
    private const int MaxLlmApiKeyLength = 255;

    private readonly ISystemConfigRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SystemConfigService(ISystemConfigRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<SystemConfigDto>> GetAsync(CancellationToken cancellationToken = default)
    {
        var config = await _repository.GetAsync(cancellationToken);
        return config is null
            ? Result<SystemConfigDto>.Failure("System configuration has not been initialised.")
            : Result<SystemConfigDto>.Success(ToDto(config));
    }

    public async Task<Result<SystemConfigDto>> UpdateAsync(
        UpdateSystemConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = Validate(request);
        if (!validation.IsSuccess)
            return Result<SystemConfigDto>.Failure(validation.Error);

        var config = await _repository.GetAsync(cancellationToken);
        if (config is null)
            return Result<SystemConfigDto>.Failure("System configuration has not been initialised.");

        config.AllocationCapPercent = request.AllocationCapPercent;
        config.TimesheetDeadlineDayOfWeek = request.TimesheetDeadlineDayOfWeek;
        config.ProjectHealthAmberThresholdPercent = request.ProjectHealthAmberThresholdPercent;
        config.ProjectHealthRedThresholdPercent = request.ProjectHealthRedThresholdPercent;
        config.LlmProvider = request.LlmProvider;
        config.LlmEndpoint = (request.LlmEndpoint ?? string.Empty).Trim();
        config.LlmModel = (request.LlmModel ?? string.Empty).Trim();
        config.LlmApiKey = (request.LlmApiKey ?? string.Empty).Trim();
        config.UpdatedAt = DateTime.UtcNow;

        _repository.Update(config);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<SystemConfigDto>.Success(ToDto(config));
    }

    private static Result Validate(UpdateSystemConfigRequest request)
    {
        if (request.AllocationCapPercent is < MinAllocationCapPercent or > MaxAllocationCapPercent)
            return Result.Failure($"Allocation cap must be between {MinAllocationCapPercent} and {MaxAllocationCapPercent}.");

        if (!Enum.IsDefined(request.TimesheetDeadlineDayOfWeek))
            return Result.Failure("Timesheet deadline day of week is invalid.");

        if (request.ProjectHealthAmberThresholdPercent is < MinThresholdPercent or > MaxThresholdPercent)
            return Result.Failure($"Amber threshold must be between {MinThresholdPercent} and {MaxThresholdPercent}.");

        if (request.ProjectHealthRedThresholdPercent is < MinThresholdPercent or > MaxThresholdPercent)
            return Result.Failure($"Red threshold must be between {MinThresholdPercent} and {MaxThresholdPercent}.");

        if (request.ProjectHealthRedThresholdPercent >= request.ProjectHealthAmberThresholdPercent)
            return Result.Failure("Red threshold must be lower than amber threshold.");

        if (!Enum.IsDefined(request.LlmProvider))
            return Result.Failure("LLM provider is invalid.");

        if (request.LlmProvider != LlmProvider.NONE)
        {
            if (string.IsNullOrWhiteSpace(request.LlmEndpoint))
                return Result.Failure("LLM endpoint is required when a provider is selected.");
            if (string.IsNullOrWhiteSpace(request.LlmModel))
                return Result.Failure("LLM model is required when a provider is selected.");
        }

        if ((request.LlmEndpoint ?? string.Empty).Length > MaxLlmEndpointLength)
            return Result.Failure($"LLM endpoint must be {MaxLlmEndpointLength} characters or fewer.");

        if ((request.LlmModel ?? string.Empty).Length > MaxLlmModelLength)
            return Result.Failure($"LLM model must be {MaxLlmModelLength} characters or fewer.");

        if ((request.LlmApiKey ?? string.Empty).Length > MaxLlmApiKeyLength)
            return Result.Failure($"LLM API key must be {MaxLlmApiKeyLength} characters or fewer.");

        return Result.Success();
    }

    private static SystemConfigDto ToDto(SystemConfiguration config) =>
        new(
            config.AllocationCapPercent,
            config.TimesheetDeadlineDayOfWeek,
            config.ProjectHealthAmberThresholdPercent,
            config.ProjectHealthRedThresholdPercent,
            config.LlmProvider,
            config.LlmEndpoint,
            config.LlmModel,
            config.LlmApiKey,
            config.UpdatedAt);
}
