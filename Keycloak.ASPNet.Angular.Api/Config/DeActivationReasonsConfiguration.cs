using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class DeActivationReasonsConfiguration : IEntityTypeConfiguration<DeActivationReasons>
    {
        public void Configure(EntityTypeBuilder<DeActivationReasons> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("DeActivationReasons");

            // Primary key
            builder.HasKey(d => d.Id);

            // Properties
            builder.Property(d => d.Description)
                   .HasMaxLength(500) // Maximum length for Description
                   .IsRequired(); // Description is required

            builder.Property(d => d.Ar_Description)
                   .HasMaxLength(500); // Maximum length for Arabic Description

            builder.Property(d => d.IsActive)
                   .HasDefaultValue(true); // Default value for IsActive (assuming it's true by default)

            builder.Property(d => d.CreatedDateTime)
                   .HasColumnType("datetime"); // DateTime for Created DateTime

            builder.Property(d => d.CreatedBy)
                   .HasMaxLength(200); // Maximum length for CreatedBy (if needed)

            builder.Property(d => d.UpdatedDateTime)
                   .HasColumnType("datetime"); // DateTime for Updated DateTime

            builder.Property(d => d.ModifiedBy)
                   .HasMaxLength(200); // Maximum length for ModifiedBy (if needed)

            // Relationships
            builder.HasOne(d => d.City) // Assuming a City is related to DeActivationReasons
                   .WithMany() // Assuming City doesn't have a collection of DeActivationReasons
                   .HasForeignKey(d => d.CityId)
                   .OnDelete(DeleteBehavior.SetNull); // Set the foreign key to null on delete (you can choose Cascade or SetNull)

            // Indexes
            builder.HasIndex(d => d.Description).IsUnique(); // Make Description unique (if needed)

            builder.HasIndex(d => d.Ar_Description); // Optional index for Arabic Description
        }
    }
}
