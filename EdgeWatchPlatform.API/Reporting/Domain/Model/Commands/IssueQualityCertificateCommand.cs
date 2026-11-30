namespace EdgeWatchPlatform.API.Reporting.Domain.Model.Commands;

/// <summary>Issues the quality certificate of a recuperation (US35, TS14) with the given template or the organization's default QUALITY_CERTIFICATE template.</summary>
public record IssueQualityCertificateCommand(int RecuperationId, int OrganizationId, int IssuedByUserId, int? ReportTemplateId);
