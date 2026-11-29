using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Categories>
    {
        public void Configure(EntityTypeBuilder<Categories> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("Categories");

            // Primary key
            builder.HasKey(c => c.CatId);

            // Properties
            builder.Property(c => c.CatDesc)
                   .HasMaxLength(200) // Maximum length for Category Description
                   .IsRequired(); // Category description is required

            builder.Property(c => c.ArCatDesc)
                   .HasMaxLength(200); // Maximum length for Arabic Category Description

            builder.Property(c => c.Commission)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Commission

            builder.Property(c => c.QouteTime)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Qoute Time

            builder.Property(c => c.CustomerComm)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Customer Commission

            builder.Property(c => c.CollComm)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Collector Commission

            builder.Property(c => c.BuyerComm)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Buyer Commission

            builder.Property(c => c.Distance)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Distance

            builder.Property(c => c.IsActive)
                   .HasDefaultValue(1); // Default value for IsActive (1 = Active)

            builder.Property(c => c.TxnType)
                   .HasDefaultValue(0); // Default value for Transaction Type (0 = Default)

            builder.Property(c => c.LockInPeriod)
                   .HasDefaultValue(0); // Default value for Lock In Period

            builder.Property(c => c.ReqLeadTime)
                   .IsRequired(); // Require Lead Time for category creation

            builder.Property(c => c.CollectorPenaltyAmt)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Collector Penalty Amount

            builder.Property(c => c.BusinessExtraHrs)
                   .HasColumnType("decimal(18,2)"); // Precision and scale for Business Extra Hours

            builder.Property(c => c.CollPenaltyTimeoutInDays)
                   .HasDefaultValue(0); // Default value for CollPenaltyTimeoutInDays

            // Relationships
            builder.HasOne(c => c.City)
                   .WithMany() // Assuming City doesn't have a collection of Categories
                   .HasForeignKey(c => c.CityId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related Categories

            builder.HasOne(c => c.Zones)
                   .WithMany() // Assuming Zone doesn't have a collection of Categories
                   .HasForeignKey(c => c.ZoneId)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete for related Categories

            // Indexes
            builder.HasIndex(c => c.ZoneId).IsUnique(); // Make Category Description unique (if necessary)

            //builder.HasIndex(c => c.ArCatDesc).IsUnique(); // Optional index for Arabic Category Description
        }
    }
}
