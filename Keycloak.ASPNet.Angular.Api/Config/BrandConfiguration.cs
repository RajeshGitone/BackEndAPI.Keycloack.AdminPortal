using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.ToTable("BrandList");

            // Configure properties
            builder.Property(b => b.BrandId)
                .IsRequired(false); // Nullable column

            builder.Property(b => b.BrandCode)
                .HasMaxLength(255) // You can set a limit, though max is nvarchar(max) in SQL
                .IsRequired(false); // Nullable field

            builder.Property(b => b.Name)
                .HasMaxLength(255) // You can set a length limit or leave it based on your needs
                .IsRequired(false);

            builder.Property(b => b.Tagline)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(b => b.Country)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(b => b.CountryCode)
                .HasMaxLength(10) // Assuming country codes are relatively short
                .IsRequired(false);

            builder.Property(b => b.ValidityInMonths)
                .IsRequired(false);

            builder.Property(b => b.BrandAcceptedCurrency)
                .HasMaxLength(50) // You can adjust the size according to your requirements
                .IsRequired(false);

            builder.Property(b => b.Description)
                .HasMaxLength(1000) // You can adjust the size depending on expected description length
                .IsRequired(false);

            builder.Property(b => b.RedemptionType)
                .HasMaxLength(50) // Adjust accordingly
                .IsRequired(false);

            builder.Property(b => b.redemption_instructions)
                .HasMaxLength(1000) // Adjust accordingly
                .IsRequired(false);

            builder.Property(b => b.Denominations)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(b => b.Categories)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(b => b.IsActive)
                .IsRequired(false); // Nullable bit field
        
        }
    }
}
