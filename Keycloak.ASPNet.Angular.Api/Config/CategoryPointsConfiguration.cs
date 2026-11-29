using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class CategoryPointsConfiguration : IEntityTypeConfiguration<CategoryPoints>
    {
        public void Configure(EntityTypeBuilder<CategoryPoints> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("CategoryPoints");

            // Primary key
            builder.HasKey(cp => cp.PointId);

            // Properties
            builder.Property(cp => cp.Category)
                   .HasMaxLength(50);

            builder.Property(cp => cp.ArCategory)
                   .HasMaxLength(50)
                   .HasColumnName("AR_Category");

            builder.Property(cp => cp.MaterialType)
                   .HasMaxLength(100);

            builder.Property(cp => cp.Uom)
                   .HasMaxLength(50);

            builder.Property(cp => cp.ArUom)
                   .HasMaxLength(50)
                   .HasColumnName("AR_UOM");

            builder.Property(cp => cp.PointsAssign)
                   .HasColumnType("money");

            builder.Property(cp => cp.Price)
                   .HasColumnType("decimal(6,2)");

            builder.Property(cp => cp.UserType)
                   .HasMaxLength(50);

            builder.Property(cp => cp.CatName)
                   .HasMaxLength(50);

            builder.Property(cp => cp.ArCatName)
                   .HasMaxLength(100)
                   .HasColumnName("AR_CatName");

            builder.Property(cp => cp.Commission)
                   .HasColumnType("money");

            builder.Property(cp => cp.Coll_Comm)
                   .HasColumnType("decimal(18,2)");

            builder.Property(cp => cp.Buyer_Comm)
                   .HasColumnType("decimal(18,2)");

            builder.Property(cp => cp.Qty)
                   .HasColumnType("decimal(18,0)");

            builder.Property(cp => cp.MinQty)
                   .HasColumnType("decimal(18,0)");

            builder.Property(cp => cp.IsActive)
                   .HasDefaultValue(1);

            builder.Property(cp => cp.Penalty)
                   .HasColumnType("decimal(18,2)");

            builder.Property(cp => cp.Vat)
                   .HasColumnType("decimal(18,2)")
                   .HasColumnName("VAT");

            builder.Property(cp => cp.VatAmount)
                   .HasColumnType("decimal(18,2)")
                   .HasColumnName("VAT_Amount");

            builder.Property(cp => cp.RequestType)
                   .HasMaxLength(50);

            // Relationships
            builder.HasOne(cp => cp.Categories)
                   .WithMany() // Assuming Categories doesn't have a collection of CategoryPoints
                   .HasForeignKey(cp => cp.CatId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related CategoryPoints

            builder.HasOne(cp => cp.Zones)
                   .WithMany() // Assuming Zones doesn't have a collection of CategoryPoints
                   .HasForeignKey(cp => cp.ZoneId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related CategoryPoints

            builder.HasOne(cp => cp.City)
                   .WithMany() // Assuming City doesn't have a collection of CategoryPoints
                   .HasForeignKey(cp => cp.CityId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related CategoryPoints

            // Indexes
           // builder.HasIndex(cp => cp.Category).IsUnique(false); // Optional: make Category index non-unique
        }
    }
}
