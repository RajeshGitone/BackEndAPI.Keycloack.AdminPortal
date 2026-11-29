using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class PromotionTypesConfiguration : IEntityTypeConfiguration<PromotionTypes>
    {
        public void Configure(EntityTypeBuilder<PromotionTypes> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("PromotionTypes");

            // Primary key
            builder.HasKey(p => p.Id);

            // Properties
            builder.Property(p => p.PromotionName)
                   .HasMaxLength(200); // Maximum length for PromotionName

            builder.Property(p => p.Ar_PromotionName)
                   .HasMaxLength(200); // Maximum length for Arabic PromotionName

            builder.Property(p => p.PromotionValueAmt)
                   .HasColumnType("decimal(18,2)"); // Set the decimal precision and scale for PromotionValueAmt

            builder.Property(p => p.IsActive)
                   .HasDefaultValue(true); // Default value for IsActive

            builder.Property(p => p.Description)
                   .HasMaxLength(500); // Maximum length for Description

            builder.Property(p => p.Ar_Description)
                   .HasMaxLength(500); // Maximum length for Arabic Description

            builder.Property(p => p.Title)
                   .HasMaxLength(200); // Maximum length for Title

            builder.Property(p => p.Ar_Title)
                   .HasMaxLength(200); // Maximum length for Arabic Title

            builder.Property(p => p.Key)
                   .HasMaxLength(500); // Maximum length for Key

            builder.Property(p => p.ShareableLink)
                   .HasMaxLength(500); // Maximum length for ShareableLink

            builder.Property(p => p.Ar_ShareableLink)
                   .HasMaxLength(500); // Maximum length for Arabic ShareableLink

            builder.Property(p => p.ShareableLink_Remarks)
                   .HasMaxLength(500); // Maximum length for ShareableLink_Remarks

            builder.Property(p => p.CreatedDateTime)
                   .HasColumnType("datetime"); // DateTime for Created DateTime

            // Relationships
            builder.HasOne(p => p.City)
                   .WithMany() // Assuming City doesn't have a collection of PromotionTypes
                   .HasForeignKey(p => p.CityId)
                   .OnDelete(DeleteBehavior.SetNull); // Set the foreign key to null on delete (you can choose Cascade or SetNull)

            // Indexes
            builder.HasIndex(p => p.PromotionName).IsUnique(); // Make PromotionName unique (if needed)

            builder.HasIndex(p => p.Ar_PromotionName).IsUnique(); // Optional index for Arabic PromotionName
        }
    }
}
