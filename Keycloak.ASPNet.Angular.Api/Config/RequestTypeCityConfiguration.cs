using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class RequestTypeCityConfiguration : IEntityTypeConfiguration<RequestTypeCity>
    {
        public void Configure(EntityTypeBuilder<RequestTypeCity> builder)
        {
            builder.ToTable("RequestTypeCity");

            // Set the primary key and map to the column 'Id'
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                   .HasColumnName("Id")
                   .IsRequired();

            // Configuring other properties
            builder.Property(r => r.RequestType)
                   .HasMaxLength(100)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.RequestTypeKey)
                   .HasMaxLength(100)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.Ar_RequestType)
                   .HasColumnName("AR_RequestType")
                   .HasMaxLength(100)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.IsActive)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.CreatedBy)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.CreatedDate)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.ModifiedBy)
                   .IsRequired(false); // Nullable

            builder.Property(r => r.ModifiedDate)
                   .IsRequired(false); // Nullable

            // Foreign key configuration for City
            builder.HasOne(r => r.City)
                   .WithMany()
                   .HasForeignKey(r => r.CityId)
                   .OnDelete(DeleteBehavior.Cascade); // If City is deleted, RequestTypeCity is also deleted

            // Foreign key configuration for Zones
            builder.HasOne(r => r.Zones)
                   .WithMany()
                   .HasForeignKey(r => r.ZoneId)
                   .OnDelete(DeleteBehavior.Restrict); // Restrict deletion if the Zone is referenced

            // Optional: Add indexes to improve query performance on frequently used columns
            builder.HasIndex(r => r.CityId);
            builder.HasIndex(r => r.ZoneId);
        }
    }
}
