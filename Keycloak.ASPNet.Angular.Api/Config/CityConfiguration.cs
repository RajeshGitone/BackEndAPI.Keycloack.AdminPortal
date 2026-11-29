using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("City");

            // Primary key
            builder.HasKey(c => c.CityId);

            // Properties
            builder.Property(c => c.CityName)
                   .HasMaxLength(100) // Maximum length of CityName
                   .IsRequired(); // Make sure CityName is required

            builder.Property(c => c.ArCityName)
                   .HasMaxLength(200); // Maximum length for Arabic City Name

            builder.Property(c => c.SubAdministrativeArea)
                   .HasMaxLength(100); // Maximum length for SubAdministrativeArea

            builder.Property(c => c.ArSubAdministrativeArea)
                   .HasMaxLength(200); // Maximum length for Arabic SubAdministrativeArea

            builder.Property(c => c.IsActive)
                   .IsRequired()
                   .HasDefaultValue(1); // Default to 1 (active)

            builder.Property(c => c.SchDuration)
                   .HasDefaultValue(0); // Default value for School Duration, if applicable

            builder.Property(c => c.Latitude)
                   .HasMaxLength(9); // Max length for Latitude (string)

            builder.Property(c => c.Longitude)
                   .HasMaxLength(9); // Max length for Longitude (string)

            builder.Property(c => c.PolygonalArea)
                   .HasMaxLength(1000); // Max length for PolygonalArea

            builder.Property(c => c.ReqFormat_RCPrefix)
                   .HasMaxLength(10); // Max length for ReqFormat_RCPrefix

            builder.Property(c => c.INVFormat_INVPrefix)
                   .HasMaxLength(10); // Max length for INVFormat_INVPrefix

            builder.Property(c => c.OTPExpireLimitInMinutes)
                   .HasColumnType("decimal(5,2)"); // Set precision for OTPExpireLimitInMinutes

            // Relationships (if any)

            builder.HasMany(c => c.Boundaries)
                   .WithOne(b => b.City)
                   .HasForeignKey(b => b.CityId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for Boundaries related to City

            // Indexes (if needed)

            builder.HasIndex(c => c.CityName).IsUnique(); // Make CityName unique
            builder.HasIndex(c => c.ArCityName).IsUnique(); // Optional index for the Arabic CityName
        }
    }
}
