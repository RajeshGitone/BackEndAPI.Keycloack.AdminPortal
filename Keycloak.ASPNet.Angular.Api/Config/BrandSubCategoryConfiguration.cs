using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Drawing.Drawing2D;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BrandSubCategoryConfiguration : IEntityTypeConfiguration<BrandSubCategory>
    {
        public void Configure(EntityTypeBuilder<BrandSubCategory> builder)

        {
            builder.ToView("View_Brandlist_SubCategoryNew");

            // Define the primary key
            builder.HasKey(b => b.BrandId);

            // Configure column types and sizes
            builder.Property(b => b.Name)
                    .HasMaxLength(255)  // Adjust the length as needed
                    .IsRequired(false);  // Set to true if the column is required

            builder.Property(b => b.BrandCode)
                    .HasMaxLength(50)  // Adjust length as needed
                    .IsRequired(false);

            builder.Property(b => b.ValidityInMonths)
                    .IsRequired(false);

            builder.Property(b => b.Tagline)
                    .HasMaxLength(500)  // Adjust the length as needed
                    .IsRequired(false);

            builder.Property(b => b.BrandAcceptedCurrency)
                    .HasMaxLength(10)  // Adjust length as needed
                    .IsRequired(false);

            builder.Property(b => b.Category)
                    .HasMaxLength(100)  // Adjust the length as needed
                    .IsRequired(false);

            builder.Property(b => b.Country)
                    .HasMaxLength(100)  // Adjust the length as needed
                    .IsRequired(false);

            builder.Property(b => b.IsActive)
                    .IsRequired(false);  // Set the column to be nullable

            }

        //public void Configure(EntityTypeBuilder<BrandSubCategory> builder)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
