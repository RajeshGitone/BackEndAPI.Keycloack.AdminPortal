using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class BusinessHoursConfiguration : IEntityTypeConfiguration<BusinessHours>
    {
        public void Configure(EntityTypeBuilder<BusinessHours> builder)
        {
            // Table name (optional, if you want to specify a custom name)
            builder.ToTable("BusinessSchedules");

            // Primary key
            builder.HasKey(b => b.Id);

            // Properties
            builder.Property(b => b.DayOfWeek)
                   .IsRequired(false)  // DayOfWeek is required
                   .HasMaxLength(200);  // Set maximum length for DayOfWeek

            builder.Property(b => b.StartTime)
                   .IsRequired(false)  // StartTime is required
                   .HasMaxLength(5);  // Set maximum length for StartTime (e.g., 08:00)

            builder.Property(b => b.EndTime)
                   .IsRequired(false)  // EndTime is required
                   .HasMaxLength(5);  // Set maximum length for EndTime (e.g., 17:00)

            builder.Property(b => b.IsWorkingDay)
                   .IsRequired(false);  // IsWorkingDay is required

            builder.Property(b => b.CreatedDateTime)
                   .HasColumnType("datetime")  // Use datetime for CreatedDateTime
                   .HasDefaultValueSql("GETDATE()");  // Default value to current date and time on creation

            builder.Property(b => b.UpdatedDateTime)
                   .HasColumnType("datetime");  // Use datetime for UpdatedDateTime

            // Relationships
            builder.HasOne(b => b.Users)
                   .WithMany()  // Assuming Users doesn't have a collection of BusinessHours
                   .HasForeignKey(b => b.UserId)
                   //.HasPrincipalKey(b => b.UserId)
                   .OnDelete(DeleteBehavior.SetNull);  // Set the foreign key to null on delete (you can choose Cascade or SetNull)


            // Indexes (if necessary)
            builder.HasIndex(b => b.UserId);  // Index for UserId for quick lookups (optional)

        }
    }
}
