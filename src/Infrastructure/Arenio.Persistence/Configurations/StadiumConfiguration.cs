using Arenio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arenio.Persistence.Configurations;

public class StadiumConfiguration : IEntityTypeConfiguration<Stadium>
{
    public void Configure(EntityTypeBuilder<Stadium> builder)
    {
        builder.HasKey(x => x.id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.City).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Address).IsRequired().HasMaxLength(250);
        builder.Property(x => x.PricePerHour).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Size).IsRequired().HasMaxLength(20);
        builder.Property(x => x.SurfaceType).IsRequired().HasMaxLength(50);
        builder.Property(x => x.StadiumOwnerProfileId).IsRequired();

        builder.HasOne(x => x.StadiumOwnerProfile)
            .WithMany(x => x.OwnedStadiums)
            .HasForeignKey(x => x.StadiumOwnerProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
