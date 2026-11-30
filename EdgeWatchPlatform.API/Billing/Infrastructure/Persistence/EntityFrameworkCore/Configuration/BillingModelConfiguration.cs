using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Billing.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class BillingModelConfiguration
{
    public static void ApplyBillingConfiguration(this ModelBuilder builder)
    {
        var plan = builder.Entity<Plan>();
        plan.HasKey(p => p.Id);
        plan.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        plan.Property(p => p.Name).HasMaxLength(60).IsRequired();
        plan.Property(p => p.PlanType).HasUpperSnakeCaseConversion(20).IsRequired();
        plan.Property(p => p.MonthlyPriceAmount).HasPrecision(12, 2).IsRequired();
        plan.Property(p => p.MonthlyPriceCurrency).HasMaxLength(3).IsRequired();
        plan.Property(p => p.MaxMonitoredSystems).IsRequired();
        plan.Property(p => p.MaxTrackedComponents).IsRequired();
        plan.Ignore(p => p.MonthlyPrice);
        plan.HasIndex(p => p.Name).IsUnique();

        var subscription = builder.Entity<Subscription>();
        subscription.HasKey(s => s.Id);
        subscription.Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        subscription.Property(s => s.OrganizationId).IsRequired();
        subscription.Property(s => s.PlanId).IsRequired();
        // The MySQL provider reads DATE columns as DateTime, so DateOnly is stored through an explicit conversion.
        subscription.Property(s => s.StartDate).HasConversion(d => d.ToDateTime(TimeOnly.MinValue), d => DateOnly.FromDateTime(d)).HasColumnType("date").IsRequired();
        subscription.Property(s => s.EndDate).HasConversion(d => d.ToDateTime(TimeOnly.MinValue), d => DateOnly.FromDateTime(d)).HasColumnType("date").IsRequired();
        subscription.Property(s => s.Status).HasUpperSnakeCaseConversion(20).IsRequired();
        subscription.HasIndex(s => new { s.OrganizationId, s.Status });
        subscription.HasOne<Plan>().WithMany().HasForeignKey(s => s.PlanId).OnDelete(DeleteBehavior.Restrict);
    }
}
