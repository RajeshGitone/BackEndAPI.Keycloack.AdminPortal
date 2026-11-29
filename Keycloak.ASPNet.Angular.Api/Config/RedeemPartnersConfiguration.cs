using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class RedeemPartnersConfiguration : IEntityTypeConfiguration<RedeemPartners>
    {
        public void Configure(EntityTypeBuilder<RedeemPartners> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("RedeemPartners");

            // Primary key
            builder.HasKey(rp => rp.ConvID);

            // Properties
            builder.Property(rp => rp.RedeemType)
                   .HasMaxLength(50); // Maximum length for RedeemType

            builder.Property(rp => rp.PartnerName)
                   .HasMaxLength(200); // Maximum length for PartnerName

            builder.Property(rp => rp.AR_PartnerName)
                   .HasMaxLength(200); // Maximum length for AR_PartnerName

            builder.Property(rp => rp.Points)
                   .HasMaxLength(50); // Maximum length for Points

            builder.Property(rp => rp.Amount)
                   .HasMaxLength(50); // Maximum length for Amount

            builder.Property(rp => rp.Photo)
                   .HasMaxLength(500); // Maximum length for Photo URL/Path

            builder.Property(rp => rp.PhotoFileName)
                   .HasMaxLength(150); // Maximum length for PhotoFileName

            builder.Property(rp => rp.PhotoContentType)
                   .HasMaxLength(150); // Maximum length for PhotoContentType

            builder.Property(rp => rp.PhotoLength)
                   .IsRequired(false); // PhotoLength is nullable (int?)

            builder.Property(rp => rp.FileName)
                   .HasMaxLength(150); // Maximum length for FileName

            builder.Property(rp => rp.ExpiryDate)
                   .HasColumnType("datetime"); // ExpiryDate column as DateTime

            builder.Property(rp => rp.RedeemKey)
                   .HasMaxLength(100); // Maximum length for RedeemKey

            builder.Property(rp => rp.IsEnabled)
                   .HasDefaultValue(1); // Default value for IsEnabled (assuming 1 is enabled)

            // Relationships
            builder.HasOne(rp => rp.City)
                   .WithMany() // Assuming City doesn't have a collection of RedeemPartners
                   .HasForeignKey(rp => rp.CityID)
                   .OnDelete(DeleteBehavior.SetNull); // Set the foreign key to null on delete

            builder.HasOne(rp => rp.Zones)
                   .WithMany() // Assuming Zones doesn't have a collection of RedeemPartners
                   .HasForeignKey(rp => rp.ZoneID)
                   .OnDelete(DeleteBehavior.SetNull); // Set the foreign key to null on delete

            // Indexes
            builder.HasIndex(rp => rp.RedeemKey).IsUnique(); // Make RedeemKey unique (if needed)
            builder.HasIndex(rp => rp.PartnerName); // Optional index for PartnerName for faster lookups
            builder.HasIndex(rp => rp.AR_PartnerName); // Optional index for AR_PartnerName for faster lookups

            // You can also define other indexes depending on the use case
        }
    }
}
