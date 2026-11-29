using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class ZoneConfiguration : IEntityTypeConfiguration<Zones>
    {
        public void Configure(EntityTypeBuilder<Zones> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("Zones");

            // Primary key
            builder.HasKey(z => z.ZoneId);

            // Properties
            builder.Property(z => z.ZoneName)
                   .HasMaxLength(200) // Maximum length of ZoneName
                   .IsRequired(); // ZoneName is required

            builder.Property(z => z.ArZoneName)
                   .HasMaxLength(200); // Maximum length for Arabic Zone Name

            builder.Property(z => z.Area)
                   .HasMaxLength(50); // Maximum length for Area

            builder.Property(z => z.AreaSize)
                   .HasMaxLength(50); // Maximum length for AreaSize

            builder.Property(z => z.Lat)
                   .HasMaxLength(50); // Maximum length for Latitude (string)

            builder.Property(z => z.Long)
                   .HasMaxLength(50); // Maximum length for Longitude (string)

            builder.Property(z => z.Description)
                   .HasMaxLength(300); // Maximum length for Description

            builder.Property(z => z.Starttime)
                   .HasMaxLength(50); // Maximum length for Starttime

            builder.Property(z => z.Endtime)
                   .HasMaxLength(50); // Maximum length for Endtime

            builder.Property(z => z.IsActive)
                   .IsRequired()
                   .HasDefaultValue(1); // Default to 1 (active)

            builder.Property(z => z.SchDuration)
                   .HasDefaultValue(0); // Default value for SchDuration

            builder.Property(z => z.PolygonalArea)
                   .HasMaxLength(1000); // Max length for PolygonalArea

            builder.Property(z => z.UserId)
                   .IsRequired(false); // Nullable UserId

            // Relationships
            builder.HasOne(z => z.City)
                   .WithMany() // Assuming City doesn't have a collection of Zones; otherwise use .WithMany(z => z.Zones)
                   .HasForeignKey(z => z.CityId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related Zones

            builder.HasMany(z => z.Boundaries)
                   .WithOne(b => b.Zone)
                   .HasForeignKey(b => b.ZoneId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for Boundaries related to Zone

            // Indexes
            builder.HasIndex(z => new { z.CityId, z.ZoneName }).IsUnique(); // Make ZoneName unique (if necessary)

            builder.HasIndex(z => z.ArZoneName).IsUnique(); // Optional index for the Arabic ZoneName
        }
    }
}
