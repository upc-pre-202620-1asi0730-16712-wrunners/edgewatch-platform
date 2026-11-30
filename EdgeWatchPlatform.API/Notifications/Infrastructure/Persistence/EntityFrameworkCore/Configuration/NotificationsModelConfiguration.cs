using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class NotificationsModelConfiguration
{
    public static void ApplyNotificationsConfiguration(this ModelBuilder builder)
    {
        var alert = builder.Entity<Alert>();
        alert.HasKey(a => a.Id);
        alert.Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
        alert.Property(a => a.OrganizationId).IsRequired();
        alert.Property(a => a.Type).HasUpperSnakeCaseConversion(30).IsRequired();
        alert.Property(a => a.Severity).HasUpperSnakeCaseConversion(20).IsRequired();
        alert.Property(a => a.TargetRole).HasMaxLength(40).IsRequired();
        alert.Property(a => a.Title).HasMaxLength(160).IsRequired();
        alert.Property(a => a.Message).HasMaxLength(500).IsRequired();
        alert.Property(a => a.SourceType).HasMaxLength(30).IsRequired();
        alert.Property(a => a.SourceId).IsRequired();
        alert.Property(a => a.Reference).HasMaxLength(120).IsRequired();
        alert.Property(a => a.Status).HasUpperSnakeCaseConversion(20).IsRequired();
        alert.Property(a => a.EmailDelivery).HasUpperSnakeCaseConversion(20).IsRequired();
        alert.Property(a => a.GeneratedAt).IsRequired();
        alert.HasIndex(a => new { a.OrganizationId, a.Status });
        alert.HasIndex(a => new { a.SourceType, a.SourceId, a.Reference, a.GeneratedAt });

        var preference = builder.Entity<NotificationPreference>();
        preference.HasKey(p => p.Id);
        preference.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        preference.Property(p => p.UserId).IsRequired();
        preference.Property(p => p.OrganizationId).IsRequired();
        preference.Property(p => p.MinimumEmailSeverity).HasUpperSnakeCaseConversion(20).IsRequired();
        preference.HasIndex(p => p.UserId).IsUnique();

        var subscription = builder.Entity<NewsletterSubscription>();
        subscription.HasKey(s => s.Id);
        subscription.Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        subscription.Property(s => s.Email).HasMaxLength(254).IsRequired();
        subscription.Property(s => s.Source).HasMaxLength(40).IsRequired();
        subscription.Property(s => s.Status).HasUpperSnakeCaseConversion(20).IsRequired();
        subscription.Property(s => s.MailchimpMemberId).HasMaxLength(64);
        subscription.HasIndex(s => s.Email).IsUnique();
    }
}
