using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Reporting.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.Reporting.Application.CommandServices;
using EdgeWatchPlatform.API.Reporting.Domain.Model;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Commands;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Errors;
using EdgeWatchPlatform.API.Reporting.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Reporting.Application.Internal.CommandServices;

public class GeneratedReportCommandService(IGeneratedReportRepository reportRepository, IReportTemplateRepository templateRepository, IUnitOfWork unitOfWork,
    ExternalTraceabilityService externalTraceabilityService, ExternalProcessMonitoringService externalProcessMonitoringService,
    ILogger<GeneratedReportCommandService> logger) : IGeneratedReportCommandService
{
    public async Task<Result<GeneratedReport>> Handle(IssueQualityCertificateCommand command, CancellationToken cancellationToken = default)
    {
        var recuperation = await externalTraceabilityService.FetchRecuperation(command.RecuperationId, cancellationToken);
        if (recuperation is null || recuperation.SupplierOrganizationId != command.OrganizationId)
            return Result<GeneratedReport>.Failure(ReportingErrors.RecuperationNotFound, ReportingError.RecuperationNotFound);
        if (recuperation.Status is not ("COMPLETED" or "DELIVERED"))
            return Result<GeneratedReport>.Failure(ReportingErrors.RecuperationNotCompleted, ReportingError.RecuperationNotCompleted);
        if (!await externalProcessMonitoringService.AllSessionsEndedWithoutShutdown(recuperation.LinkedSessionIds, cancellationToken))
            return Result<GeneratedReport>.Failure(ReportingErrors.SessionsWithDeviations, ReportingError.SessionsWithDeviations);

        ReportTemplate? template;
        if (command.ReportTemplateId is { } templateId)
        {
            template = await templateRepository.FindByIdAsync(templateId, cancellationToken);
            if (template is null || template.OrganizationId != command.OrganizationId || template.ReportKind != ReportKind.QualityCertificate)
                return Result<GeneratedReport>.Failure(ReportingErrors.ReportTemplateNotFound, ReportingError.ReportTemplateNotFound);
            if (!template.IsActive) return Result<GeneratedReport>.Failure(ReportingErrors.ReportTemplateArchived, ReportingError.ReportTemplateArchived);
        }
        else
        {
            template = (await templateRepository.FindDefaultsByOrganizationIdAndKindAsync(command.OrganizationId, ReportKind.QualityCertificate, cancellationToken)).FirstOrDefault(t => t.IsActive)
                       ?? (await templateRepository.FindByOrganizationIdAsync(command.OrganizationId, ReportKind.QualityCertificate, cancellationToken)).FirstOrDefault(t => t.IsActive);
            if (template is null) return Result<GeneratedReport>.Failure(ReportingErrors.NoCertificateTemplate, ReportingError.NoCertificateTemplate);
        }

        var fileName = $"quality-certificate-{recuperation.WorkOrderNumber}-{DateTime.UtcNow:yyyyMMdd}.pdf";
        return await Handle(new RegisterGeneratedReportCommand(template.Id, command.OrganizationId, command.IssuedByUserId, ReportSubjectType.Recuperation,
            recuperation.Id, fileName, null, null), cancellationToken);
    }

    public async Task<Result<GeneratedReport>> Handle(RegisterGeneratedReportCommand command, CancellationToken cancellationToken = default)
    {
        var template = await templateRepository.FindByIdAsync(command.ReportTemplateId, cancellationToken);
        if (template is null || template.OrganizationId != command.OrganizationId)
            return Result<GeneratedReport>.Failure(ReportingErrors.ReportTemplateNotFound, ReportingError.ReportTemplateNotFound);
        if (!template.IsActive) return Result<GeneratedReport>.Failure(ReportingErrors.ReportTemplateArchived, ReportingError.ReportTemplateArchived);

        try
        {
            var report = new GeneratedReport(command);
            await reportRepository.AddAsync(report, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<GeneratedReport>.Success(report);
        }
        catch (ArgumentException ex)
        {
            return Result<GeneratedReport>.Failure(ReportingErrors.InvalidTemplateLayout(ex.Message), ReportingError.InvalidTemplateLayout);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error registering a generated report for template {ReportTemplateId}", command.ReportTemplateId);
            return Result<GeneratedReport>.Failure(ReportingErrors.InternalServerError, ReportingError.InternalServerError);
        }
    }
}
