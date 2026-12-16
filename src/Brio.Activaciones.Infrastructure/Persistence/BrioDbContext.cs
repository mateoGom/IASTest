using Brio.Activaciones.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brio.Activaciones.Infrastructure.Persistence;

public sealed class BrioDbContext : DbContext
{
    public BrioDbContext(DbContextOptions<BrioDbContext> options)
        : base(options)
    {
    }

    internal DbSet<CampaignRecord> Campaigns => Set<CampaignRecord>();

    internal DbSet<CampaignPromoterAssignmentRecord> CampaignPromoterAssignments =>
        Set<CampaignPromoterAssignmentRecord>();

    internal DbSet<ProspectRecord> Prospects => Set<ProspectRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CampaignRecord>(entity =>
        {
            entity.ToTable("campaigns");
            entity.HasKey(campaign => campaign.Id);
            entity.HasIndex(campaign => campaign.Code).IsUnique();
            entity.Property(campaign => campaign.Code).HasMaxLength(50).IsRequired();
            entity.Property(campaign => campaign.BrandName).HasMaxLength(200).IsRequired();
            entity.Property(campaign => campaign.Name).HasMaxLength(200).IsRequired();
            entity.Property(campaign => campaign.PolicyVersion).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<CampaignPromoterAssignmentRecord>(entity =>
        {
            entity.ToTable("campaign_promoter_assignments");
            entity.HasKey(assignment => new { assignment.CampaignId, assignment.PromoterId });
            entity.HasIndex(assignment => assignment.PromoterId);
            entity.Property(assignment => assignment.PromoterId).HasMaxLength(50).IsRequired();
            entity.HasOne<CampaignRecord>()
                .WithMany()
                .HasForeignKey(assignment => assignment.CampaignId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProspectRecord>(entity =>
        {
            entity.ToTable("prospects");
            entity.HasKey(prospect => prospect.Id);
            entity.HasIndex(prospect => new
            {
                prospect.CampaignId,
                prospect.DocumentType,
                prospect.DocumentNumber
            }).IsUnique().HasFilter("[DeletedAt] IS NULL");
            entity.HasIndex(prospect => new { prospect.CampaignId, prospect.RegisteredAt });
            entity.HasOne<CampaignRecord>()
                .WithMany()
                .HasForeignKey(prospect => prospect.CampaignId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(prospect => prospect.DocumentNumber).HasMaxLength(12).IsRequired();
            entity.Property(prospect => prospect.FirstName).HasMaxLength(150).IsRequired();
            entity.Property(prospect => prospect.LastName).HasMaxLength(150).IsRequired();
            entity.Property(prospect => prospect.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(prospect => prospect.Email).HasMaxLength(254).IsRequired();
            entity.Property(prospect => prospect.City).HasMaxLength(100).IsRequired();
            entity.Property(prospect => prospect.AuthorizedChannels).HasMaxLength(100).IsRequired();
            entity.Property(prospect => prospect.PolicyVersion).HasMaxLength(30).IsRequired();
            entity.Property(prospect => prospect.PromoterId).HasMaxLength(50).IsRequired();
            entity.Property(prospect => prospect.DeletedAt);
        });
    }
}
