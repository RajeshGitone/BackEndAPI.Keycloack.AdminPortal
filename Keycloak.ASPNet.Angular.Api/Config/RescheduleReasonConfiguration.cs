using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class RescheduleReasonConfiguration : IEntityTypeConfiguration<RescheduleReason>
    {
        public void Configure(EntityTypeBuilder<RescheduleReason> builder)
        {
            // Table name (RescheduleReason)
            builder.ToTable("RescheduleReason");

            // Primary key
            builder.HasKey(r => r.LineId);

            // Properties
            builder.Property(r => r.Category)
                   .HasMaxLength(100)  // Maximum length for Category
                   .IsRequired(false); // Category is nullable

            builder.Property(r => r.ReqCategory)
                   .HasMaxLength(100)  // Maximum length for Requested Category
                   .IsRequired(false); // ReqCategory is nullable

            builder.Property(r => r.Description)
                   .HasMaxLength(500)  // Maximum length for Description
                   .IsRequired(false); // Description is nullable

            builder.Property(r => r.AR_Description)
                   .HasMaxLength(500)  // Maximum length for Arabic Description
                   .IsRequired(false); // AR_Description is nullable

            builder.Property(r => r.CatDesc)
                   .HasMaxLength(200)  // Maximum length for Category Description
                   .IsRequired(false); // CatDesc is nullable

            builder.Property(r => r.UserType)
                   .HasMaxLength(50)   // Maximum length for UserType
                   .IsRequired(false); // UserType is nullable

            // Default values (if any)
            // Example: setting default value for any field
            // builder.Property(r => r.IsActive)
            //        .HasDefaultValue(1); // Example: default value for IsActive

            // Optional: If you need to enforce a unique constraint or index on certain columns
            // builder.HasIndex(r => r.Category).IsUnique(); // Example: making Category unique
        }
    }
}
