
using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.Teams;

public class TeamConfig : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("Teams");

        builder.IsMultiTenant();

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.ShortName)
            .HasMaxLength(50);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.Logo)
            .HasMaxLength(2048);

        builder.Property(t => t.City)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.ContactPerson)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.ContactMobile)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.ContactEmail)
            .HasMaxLength(256);

        builder.Property(t => t.TeamColor)
            .HasMaxLength(20);

        builder.Property(t => t.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(t => t.Name);

        builder.HasIndex(t => t.ShortName);
    }
}
