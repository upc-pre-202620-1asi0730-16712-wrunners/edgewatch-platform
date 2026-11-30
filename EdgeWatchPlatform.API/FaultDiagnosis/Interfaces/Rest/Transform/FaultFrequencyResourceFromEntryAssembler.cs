using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.FaultDiagnosis.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.FaultDiagnosis.Interfaces.Rest.Transform;

public static class FaultFrequencyResourceFromEntryAssembler
{
    public static FaultFrequencyResource ToResourceFromEntry(FaultFrequencyEntry e) =>
        new(e.HvofSystemId, e.Parameter, e.Band.ToUpperSnakeCase().ToLowerInvariant(), e.Cases, e.OpenCases, e.RecurringCases, e.FirstEpochMillis, e.LastEpochMillis);
}
