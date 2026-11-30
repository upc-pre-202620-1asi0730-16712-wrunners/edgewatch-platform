using System.ComponentModel.DataAnnotations;

namespace EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Resources;

/// <summary>Optional body of POST /recuperations/{id}/quality-certificate: the template to use (the default QUALITY_CERTIFICATE template otherwise).</summary>
public record IssueQualityCertificateResource([Range(1, int.MaxValue, ErrorMessage = "InvalidReportTemplateId")] int? ReportTemplateId);
