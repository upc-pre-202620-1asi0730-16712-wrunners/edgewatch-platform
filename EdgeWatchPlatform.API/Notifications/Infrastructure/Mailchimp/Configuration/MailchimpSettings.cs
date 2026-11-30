namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Mailchimp.Configuration;

/// <summary>Mailchimp settings bound from the <c>Mailchimp</c> section; every value may reference an environment variable (<c>%NAME%</c>).</summary>
public class MailchimpSettings
{
    /// <summary>Mailchimp Transactional (Mandrill) API key used to e-mail alerts.</summary>
    public string TransactionalApiKey { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "EdgeWatch";

    /// <summary>Mailchimp Marketing API key (<c>xxxx-us21</c>), its data center (<c>us21</c>) and the newsletter audience id.</summary>
    public string ApiKey { get; set; } = string.Empty;
    public string ServerPrefix { get; set; } = string.Empty;
    public string AudienceId { get; set; } = string.Empty;

    public string Resolve(string value) => Environment.ExpandEnvironmentVariables(value ?? string.Empty).Trim();
    public bool HasValue(string value) { var v = Resolve(value); return v.Length > 0 && !v.StartsWith('%'); }
}
