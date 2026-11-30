namespace EdgeWatchPlatform.API.Reporting.Domain.Model;

public enum ReportingError
{
    None,
    ReportTemplateNotFound,
    GeneratedReportNotFound,
    DuplicateReportTemplate,
    ReportTemplateArchived,
    InvalidTemplateTransition,
    InvalidTemplateLayout,
    Forbidden,
    RecuperationNotFound,
    RecuperationNotCompleted,
    SessionsWithDeviations,
    NoCertificateTemplate,
    ComponentNotFound,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
