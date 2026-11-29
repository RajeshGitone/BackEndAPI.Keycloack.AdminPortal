using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class VehiclesConfiguration : IEntityTypeConfiguration<Vehicles>
    {
        public void Configure(EntityTypeBuilder<Vehicles> builder)
        {
            builder.ToTable("Vehicles");

            // Primary key
            builder.HasKey(v => v.VehID);

            // Column configurations
            builder.Property(v => v.VehName)
                  .HasMaxLength(50)
                  .IsRequired(false); // Nullable property

            builder.Property(v => v.VehNo)
                  .HasMaxLength(50)
                  .IsRequired(false); // Nullable property

            builder.Property(v => v.DriverName)
                  .HasMaxLength(100)
                  .IsRequired(false); // Nullable property

            builder.Property(v => v.ZoneName)
                  .HasMaxLength(50)
                  .IsRequired(false); // Nullable property

            builder.Property(v => v.Mobile)
                  .HasMaxLength(50)
                  .IsRequired(false); // Nullable property

            // Relationships
            builder.HasOne(v => v.User)
                  .WithMany()
                  .HasForeignKey(v => v.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(v => v.Zone)
                  .WithMany()
                  .HasForeignKey(v => v.ZoneID)
                  .OnDelete(DeleteBehavior.SetNull);

            // Configure default values or additional constraints if needed
            builder.Property(v => v.ZoneID)
                  .IsRequired(false);
        
        }
    }
}
