using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class BusinessPromoCodesConfiguration : IEntityTypeConfiguration<BusinessPromoCodes>
    {
        public void Configure(EntityTypeBuilder<BusinessPromoCodes> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("BusinessPromoCodes");

            // Primary key
            builder.HasKey(b => b.Id);

            // Properties
            builder.Property(b => b.PromotionCode)
                   .HasMaxLength(50) // Maximum length for Promotion Code
                   .IsRequired(); // Assuming PromotionCode is required

            builder.Property(b => b.PromotionId)
                 .IsRequired(); // PromotionId should be required if it's a foreign key
                 

            builder.Property(b => b.IsActive)
                   .HasDefaultValue(true); // Default value for IsActive (assuming it's true by default)

            builder.Property(b => b.PromoAmount)
                   .HasColumnType("decimal(18, 2)"); // Define the precision and scale for PromoAmount

            builder.Property(b => b.CreatedDate)
                   .HasColumnType("datetime"); // DateTime for Created Date

            builder.Property(b => b.CreatedBy)
                   .HasMaxLength(200); // Maximum length for CreatedBy (if needed)

            builder.Property(b => b.UpdatedDate)
                   .HasColumnType("datetime"); // DateTime for Updated Date

            builder.Property(b => b.UpdatedBy)
                   .HasMaxLength(200); // Maximum length for UpdatedBy (if needed)

            //builder.Property(b => b.ReqSubType)
            //       .HasMaxLength(100); // Maximum length for ReqSubType (if needed)

            // Relationships
            builder.HasOne(b => b.PromotionTypes) // Assuming Promotion is a related entity
                   .WithMany() // Assuming Promotion doesn't have a collection of BusinessPromoCodes
                   .HasForeignKey(b => b.PromotionId)
                   .OnDelete(DeleteBehavior.SetNull); // Set PromotionId to null on delete (you can choose Cascade or SetNull)

            // Indexes
            builder.HasIndex(b => b.PromotionCode).IsUnique(); // Make PromotionCode unique (if needed)
           

            // Optionally you can define constraints or other indexes based on other properties
            builder.HasIndex(b => b.PromotionId); // Index on PromotionId if needed
        }
    }
}
