using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class CollectorAssignmentConfiguration : IEntityTypeConfiguration<CollectorAssignment>
    {
        public void Configure(EntityTypeBuilder<CollectorAssignment> builder)
        {
            builder.ToTable("CollectorAssignment");  // Define the table name

            builder.HasKey(ca => ca.AssignID);  // Set the primary key

            //// Configure AssignID to auto-increment (identity column)
            //builder.Property(e => e.AssignID)
            //    .ValueGeneratedOnAdd(); // Ensures that it auto-increments

            // Sch_Date configuration
            builder.Property(e => e.Sch_Date)
                .IsRequired(false); // Nullable DateTime

            // Sch_Time configuration
            builder.Property(e => e.Sch_Time)
                .HasMaxLength(50)  // varchar(50)
                .IsRequired(false); // Can be null

            // CollectorID configuration
            builder.Property(e => e.CollectorID)
                .IsRequired(false); // Nullable int

            // Collector configuration (relation with Users)
            builder.HasOne(e => e.Collector)
                .WithMany()  // Adjust as per your model relationship
                .HasForeignKey(e => e.CollectorID)
                .OnDelete(DeleteBehavior.SetNull); // Nullable

            builder.Property(ca => ca.ZoneID)
               .HasColumnName("ZoneID")
               .HasColumnType("bigint")
               .IsRequired(false); // Nullable

            // ReqID configuration
            builder.Property(e => e.ReqID)
                .IsRequired(false); // Nullable long (bigint)

            // CollectorName configuration
            builder.Property(e => e.CollectorName)
                .HasMaxLength(50)  // varchar(50)
                .IsRequired(false); // Can be null

            // isSubmitted configuration
            builder.Property(e => e.isSubmitted)
                .IsRequired(false); // Nullable int

            // Selected configuration
            builder.Property(e => e.Selected)
                .IsRequired(false); // Nullable int

            // User_Amount configuration
            builder.Property(e => e.User_Amount)
                .IsRequired(false); // Nullable decimal

            // BuyerID configuration
            builder.Property(e => e.BuyerID)
                .IsRequired(false); // Nullable int

            // NotificationToken configuration
            builder.Property(e => e.NotificationToken)
                .HasColumnType("nvarchar(max)") // for large text (nvarchar(max))
                .IsRequired(false); // Can be null

            // Zones configuration (relation with Zones)
            builder.HasOne(ca => ca.Zones)
                .WithMany()  // Adjust as per your model relationship
                .HasForeignKey(ca => ca.ZoneID)
                .HasPrincipalKey(z => z.ZoneId)
                .OnDelete(DeleteBehavior.SetNull); // Nullable
                                                   // Relationships
            builder.HasOne(e => e.Collector)
                .WithMany()  // Adjust as per your model relationship
                .HasForeignKey(e => e.CollectorID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(ca => ca.ZoneID)
               .HasConversion<int?>(
                   v => (int?)v,
                   v => (int?)v);

        }
    }
}
