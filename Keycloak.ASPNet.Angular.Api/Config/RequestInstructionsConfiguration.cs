using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class RequestInstructionsConfiguration : IEntityTypeConfiguration<RequestInstructions>
    {
        public void Configure(EntityTypeBuilder<RequestInstructions> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("RequestInstructions");

            // Primary key
            builder.HasKey(r => r.Id);

            // Properties
            builder.Property(r => r.Description)
                   .HasMaxLength(1000) // Maximum length for Description
                   .IsRequired(); // Description is required

            builder.Property(r => r.Ar_Description)
                   .HasMaxLength(1000); // Maximum length for Arabic Description

            builder.Property(r => r.IsActive)
                   .HasDefaultValue(true); // Default value for IsActive (assuming it's true by default)

            builder.Property(r => r.Img_Path)
                   .HasMaxLength(500); // Maximum length for Img_Path

            builder.Property(r => r.DocFileName)
                   .HasMaxLength(250); // Maximum length for DocFileName

            builder.Property(r => r.DocContentType)
                   .HasMaxLength(150); // Maximum length for DocContentType

            builder.Property(r => r.DocLength)
                   .HasDefaultValue(0); // Default value for DocLength (if it's 0 by default)

            builder.Property(r => r.CreatedDateTime)
                   .HasColumnType("datetime"); // DateTime for CreatedDateTime

            builder.Property(r => r.CreatedBy)
                   .HasMaxLength(200); // Maximum length for CreatedBy (if needed)

            builder.Property(r => r.UpdatedDateTime)
                   .HasColumnType("datetime"); // DateTime for UpdatedDateTime

            builder.Property(r => r.UpdatedBy)
                   .HasMaxLength(200); // Maximum length for UpdatedBy (if needed)

            // Relationships
            builder.HasOne(r => r.City) // Assuming a City is related to RequestInstructions
                   .WithMany() // Assuming City doesn't have a collection of RequestInstructions
                   .HasForeignKey(r => r.CityId)
                   .OnDelete(DeleteBehavior.SetNull); // Set the foreign key to null on delete (you can choose Cascade or SetNull)

            // Indexes
            builder.HasIndex(r => r.Description).IsUnique(); // Make Description unique (if needed)

            builder.HasIndex(r => r.Ar_Description); // Optional index for Arabic Description
        }
    }
}
