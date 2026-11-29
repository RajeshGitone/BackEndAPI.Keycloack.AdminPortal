using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BrandSubCategoryListConfiguration : IEntityTypeConfiguration<BrandSubCategoryList>
    {
        public void Configure(EntityTypeBuilder<BrandSubCategoryList> builder)
        {
            builder.ToView("View_Brandlist_SubCategory");

            builder.HasKey(b => b.BrandId);  // Ensure BrandId is unique

            builder.Property(b => b.BrandId)
                    .HasColumnType("int")
                    .IsRequired();  // BrandId must be required as it is part of the primary key

            builder.Property(b => b.IsActive)
                    .HasColumnType("bit")
                    .IsRequired(false);  // 'IsActive' is nullable

            builder.Property(b => b.IsGeneric)
                    .HasColumnType("bit")
                    .IsRequired(false);  // 'IsGeneric' is nullable

            builder.Property(b => b.BrandCode)
                    .HasColumnType("nvarchar(max)") // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'BrandCode' is nullable

            builder.Property(b => b.PinRedeemable)
                    .HasColumnType("bit")
                    .IsRequired(false);  // 'PinRedeemable' is nullable

            builder.Property(b => b.Name)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Name' is nullable

            builder.Property(b => b.Logo)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Logo' is nullable

            builder.Property(b => b.ProductImage)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'ProductImage' is nullable

            builder.Property(b => b.Country)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Country' is nullable

            builder.Property(b => b.CountryCode)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'CountryCode' is nullable

            builder.Property(b => b.ValidityInMonths)
                    .HasColumnType("int")
                    .IsRequired(false);  // 'ValidityInMonths' is nullable

            builder.Property(b => b.VariableAmount)
                    .HasColumnType("bit")
                    .IsRequired(false);  // 'VariableAmount' is nullable

            builder.Property(b => b.Tagline)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Tagline' is nullable

            builder.Property(b => b.Description)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Description' is nullable

            builder.Property(b => b.BrandAcceptedCurrency)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'BrandAcceptedCurrency' is nullable

            builder.Property(b => b.RedemptionType)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'RedemptionType' is nullable

            builder.Property(b => b.redemption_instructions)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'RedemptionInstructions' is nullable

            builder.Property(b => b.DetailUrl)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'DetailUrl' is nullable

            builder.Property(b => b.LocationUrl)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'LocationUrl' is nullable

            builder.Property(b => b.Denominations)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Denominations' is nullable

            builder.Property(b => b.Modified_Dt)
                    .HasColumnType("datetime2")
                    .IsRequired(false);  // 'Modified_Dt' is nullable

            builder.Property(b => b.Category)
                    .HasColumnType("nvarchar(max)")  // MaxLength of -1 indicates nvarchar(max)
                    .IsRequired(false);  // 'Category' is nullable
        }
    }

}
