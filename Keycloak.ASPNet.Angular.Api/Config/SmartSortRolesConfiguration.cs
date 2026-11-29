using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class SmartSortRolesConfiguration : IEntityTypeConfiguration<SmartSort_Roles>
    {
        public void Configure(EntityTypeBuilder<SmartSort_Roles> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("SmartSort_Roles");

            // Primary key
            builder.HasKey(r => r.Id);

            // Properties
            builder.Property(r => r.UserType)
                   .HasMaxLength(100); // Maximum length for UserType

            builder.Property(r => r.ReqSubType)
                   .HasMaxLength(100); // Maximum length for ReqSubType

            builder.Property(r => r.RoleName)
                   .HasMaxLength(200); // Maximum length for Role Name

            builder.Property(r => r.Ar_RoleName)
                   .HasMaxLength(200); // Maximum length for Arabic Role Name

            builder.Property(r => r.Description)
                   .HasMaxLength(500); // Maximum length for Description

            builder.Property(r => r.Ar_Description)
                   .HasMaxLength(500); // Maximum length for Arabic Description

            builder.Property(r => r.RoleKey)
                   .HasMaxLength(100); // Maximum length for Role Key

            builder.Property(r => r.CreatedDateTime)
                   .HasColumnType("datetime"); // DateTime for Created Date

            builder.Property(r => r.CreatedBy)
                   .HasMaxLength(100); // Maximum length for CreatedBy

            builder.Property(r => r.SavedAddressLimit)
                   .HasDefaultValue(0); // Default value for Saved Address Limit



            builder.HasOne(r => r.City)
                   .WithMany() // Assuming City doesn't have a collection of Zones; otherwise use .WithMany(z => z.Zones)
                   .HasForeignKey(r => r.CityId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related Zones

            // Indexes
            builder.HasIndex(r => r.RoleName).IsUnique(); // Make Role Name unique (if necessary)

            builder.HasIndex(r => r.Ar_RoleName).IsUnique(); // Optional index for Arabic Role Name
        }
    }
}
