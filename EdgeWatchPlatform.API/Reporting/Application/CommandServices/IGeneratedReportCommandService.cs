using EdgeWatchPlatform.API.Reporting.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Commands;
using EdgeWatchPlatform.API.Shared.Application.Model;

namespace EdgeWatchPlatform.API.Reporting.Application.CommandServices;

public interface IGeneratedReportCommandService
{
    Task<Result<GeneratedReport>> Handle(RegisterGeneratedReportCommand command, CancellationToken cancellationToken = default);

    /// <summary>US35 / TS14: issues the quality certificate of a COMPLETED or DELIVERED recuperation whose sessions ended without shutdown readings.</summary>
    Task<Result<GeneratedReport>> Handle(IssueQualityCertificateCommand command, CancellationToken cancellationToken = default);
}
