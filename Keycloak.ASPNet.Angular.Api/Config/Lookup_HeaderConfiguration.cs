using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class LookUp_HeaderConfiguration : IEntityTypeConfiguration<LookUp_Header>
    {
        public void Configure(EntityTypeBuilder<LookUp_Header> builder)
        {
            // Table name (LookUp_Header)
            builder.ToTable("LookUp_Header");

            // Primary key
            builder.HasKey(l => l.LookId);

            // Properties
            builder.Property(l => l.LookId)
                .IsRequired(); // LookId is the primary key and should be required

            builder.Property(l => l.LookupType)
                .IsRequired(false); // LookupType is nullable

            builder.Property(l => l.Description)
                .HasMaxLength(100)  // Maximum length for Description
                .IsRequired(false); // Description is nullable

            builder.Property(l => l.MajorCat)
                .HasMaxLength(50)  // Maximum length for MajorCat
                .IsRequired(false); // MajorCat is nullable

            builder.Property(l => l.ArDescription)
                .HasMaxLength(100)  // Maximum length for Arabic Description
                .IsRequired(false); // AR_Description is nullable

            builder.Property(l => l.ArMajorCat)
                .HasMaxLength(100)  // Maximum length for Arabic MajorCat
                .IsRequired(false); // AR_MajorCat is nullable

            // Default values (if any, for example)
            builder.Property(l => l.LookupType)
                .HasDefaultValue(0); // Default value for LookupType if it’s not set (optional)

            // Indexes (optional)
            // If you need any unique indexes, you can add them here
            // builder.HasIndex(l => l.Description).IsUnique(); // Example: Making Description unique
        }
    }
}
