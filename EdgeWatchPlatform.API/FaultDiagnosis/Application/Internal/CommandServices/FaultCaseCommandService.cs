using EdgeWatchPlatform.API.FaultDiagnosis.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using EdgeWatchPlatform.API.FaultDiagnosis.Application.CommandServices;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Commands;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Errors;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.FaultDiagnosis.Application.Internal.CommandServices;

public class FaultCaseCommandService(
    IFaultCaseRepository caseRepository,
    IFaultRuleRepository ruleRepository,
    IUnitOfWork unitOfWork,
    IOptions<FaultRecurrenceSettings> recurrenceOptions,
    ILogger<FaultCaseCommandService> logger) : IFaultCaseCommandService
{
    private readonly FaultRecurrenceSettings _recurrence = recurrenceOptions.Value;

    /// <inheritdoc />
    public async Task<FaultCase?> Handle(OpenFaultCaseCommand command, CancellationToken cancellationToken = default)
    {
        var rule = await ruleRepository.FindByOrganizationIdAndParameterAndBandAsync(command.OrganizationId, command.Parameter, command.Band, cancellationToken);
        if (rule is null) return null;

        var latest = await caseRepository.FindLatestBySpraySessionIdAndParameterAndBandAsync(command.SpraySessionId, command.Parameter, command.Band, cancellationToken);
        if (latest is not null && command.EpochMillis - latest.EpochMillis < rule.CooldownSeconds * 1000L) return null;

        var faultCase = new FaultCase(command.OrganizationId, command.SpraySessionId, command.HvofSystemId, command.Parameter, command.Band,
            command.Value, command.EpochMillis, rule);
        await caseRepository.AddAsync(faultCase, cancellationToken);

        // US29: the new case plus the ones of the same system, parameter and band within the period reach the threshold → recurring pattern.
        var since = command.EpochMillis - _recurrence.RecurrencePeriodDays * 86_400_000L;
        var occurrences = await caseRepository.CountByHvofSystemIdAndParameterAndBandSinceAsync(command.HvofSystemId, command.Parameter, command.Band, since, cancellationToken);
        if (occurrences >= _recurrence.RecurrenceThreshold) faultCase.MarkRecurring(occurrences, _recurrence.RecurrencePeriodDays);
        return faultCase;
    }

    public async Task<Result<FaultCase>> Handle(AcknowledgeFaultCaseCommand command, CancellationToken cancellationToken = default)
    {
        var faultCase = await caseRepository.FindByIdAsync(command.FaultCaseId, cancellationToken);
        if (faultCase is null) return Result<FaultCase>.Failure(FaultDiagnosisErrors.FaultCaseNotFound, FaultDiagnosisError.FaultCaseNotFound);
        if (!faultCase.TryAcknowledge(command.UserId))
            return Result<FaultCase>.Failure(FaultDiagnosisErrors.InvalidFaultCaseTransition, FaultDiagnosisError.InvalidFaultCaseTransition);
        return await Persist(faultCase, cancellationToken);
    }

    public async Task<Result<FaultCase>> Handle(ResolveFaultCaseCommand command, CancellationToken cancellationToken = default)
    {
        var faultCase = await caseRepository.FindByIdAsync(command.FaultCaseId, cancellationToken);
        if (faultCase is null) return Result<FaultCase>.Failure(FaultDiagnosisErrors.FaultCaseNotFound, FaultDiagnosisError.FaultCaseNotFound);
        if (!faultCase.TryResolve(command.UserId, command.ResolutionNotes))
            return Result<FaultCase>.Failure(FaultDiagnosisErrors.InvalidFaultCaseTransition, FaultDiagnosisError.InvalidFaultCaseTransition);
        return await Persist(faultCase, cancellationToken);
    }

    private async Task<Result<FaultCase>> Persist(FaultCase faultCase, CancellationToken cancellationToken)
    {
        try
        {
            caseRepository.Update(faultCase);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<FaultCase>.Success(faultCase);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error updating fault case {FaultCaseId}", faultCase.Id);
            return Result<FaultCase>.Failure(FaultDiagnosisErrors.InternalServerError, FaultDiagnosisError.InternalServerError);
        }
    }
}
