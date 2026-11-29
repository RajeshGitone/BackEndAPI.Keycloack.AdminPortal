using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class RejectedReasonsConfiguration : IEntityTypeConfiguration<Rejectedreasons>
    {
        public void Configure(EntityTypeBuilder<Rejectedreasons> builder)
        {
            // Table name (Rejectedreasons)
            builder.ToTable("RejectedReasons");

            // Primary key
            builder.HasKey(r => r.LineID);

            // Properties configuration

            builder.Property(r => r.LineID)
                   .HasColumnType("numeric(18, 0)") // Column type for LineID
                   .IsRequired(); // LineID is required (as it is a key)

            builder.Property(r => r.Category)
                   .HasMaxLength(50)  // Maximum length for Category
                   .IsRequired(false); // Category is nullable

            builder.Property(r => r.ReqCategory)
                   .HasMaxLength(50)  // Maximum length for ReqCategory
                   .IsRequired(false); // ReqCategory is nullable

            builder.Property(r => r.Description)
                   .HasMaxLength(200)  // Maximum length for Description
                   .IsRequired(false); // Description is nullable

            builder.Property(r => r.AR_Description)
                   .HasMaxLength(200)  // Maximum length for AR_Description
                   .IsRequired(false); // AR_Description is nullable

            builder.Property(r => r.CatDesc)
                   .HasMaxLength(50)  // Maximum length for CatDesc
                   .IsRequired(false); // CatDesc is nullable

            builder.Property(r => r.ValueID)
                   .IsRequired(false); // ValueID is nullable

            builder.Property(r => r.UserType)
                   .HasMaxLength(100)  // Maximum length for UserType
                   .IsRequired(false); // UserType is nullable

            builder.Property(r => r.ApplicableFor)
                   .HasMaxLength(100)  // Maximum length for ApplicableFor
                   .IsRequired(false); // ApplicableFor is nullable

            // Optional: You can add indexes if needed. For example:
            // builder.HasIndex(r => r.Category).HasName("IX_Category"); // Index on Category if needed

            // You can also add any default values or constraints if required. For example:
            // builder.Property(r => r.SomeProperty).HasDefaultValue(0); // Default value if needed
        }
    }
}
