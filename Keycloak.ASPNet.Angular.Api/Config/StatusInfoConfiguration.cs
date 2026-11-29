using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class StatusInfoConfiguration : IEntityTypeConfiguration<StatusInfo>
    {
        public void Configure(EntityTypeBuilder<StatusInfo> builder)
        {
            // Table name (StatusInfo)
            builder.ToTable("StatusInfo");

            // Primary key
            builder.HasKey(s => s.StatusID);

            // Properties
            builder.Property(s => s.Category)
                   .HasMaxLength(150)  // Maximum length for Category
                   .IsRequired(false); // Category is nullable

            builder.Property(s => s.ChStatus)
                   .HasMaxLength(500)  // Maximum length for Current Status
                   .IsRequired(false); // ChStatus is nullable

            builder.Property(s => s.AR_ChStatus)
                   .HasMaxLength(500)  // Maximum length for Current Status in Arabic
                   .IsRequired(false); // AR_ChStatus is nullable

            builder.Property(s => s.CollStatus)
                   .HasMaxLength(500)  // Maximum length for Collection Status
                   .IsRequired(false); // CollStatus is nullable

            builder.Property(s => s.AR_CollStatus)
                   .HasMaxLength(500)  // Maximum length for Collection Status in Arabic
                   .IsRequired(false); // AR_CollStatus is nullable

            builder.Property(s => s.BuyStatus)
                   .HasMaxLength(500)  // Maximum length for Buying Status
                   .IsRequired(false); // BuyStatus is nullable

            builder.Property(s => s.AR_BuyStatus)
                   .HasMaxLength(500)  // Maximum length for Buying Status in Arabic
                   .IsRequired(false); // AR_BuyStatus is nullable

            builder.Property(s => s.StatusType)
                   .IsRequired(false); // StatusType is nullable

            builder.Property(s => s.UserType)
                   .HasMaxLength(50)  // Maximum length for UserType
                   .IsRequired(false); // UserType is nullable

            // Default values
            builder.Property(s => s.StatusType)
                   .HasDefaultValue(1); // Default value for StatusType, assuming 1 is the default type

            // Optional: If you want to create indexes on some fields, you can add them here
            // builder.HasIndex(s => s.Category).IsUnique(); // Example: Make Category unique if necessary
        }
    }
}
