using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class Notification_HistoryConfiguration : IEntityTypeConfiguration<Notification_History>
    {
        public void Configure(EntityTypeBuilder<Notification_History> builder)
        {
            // Table name configuration
            builder.ToTable("Notification_History");

            // Primary Key
            builder.HasKey(n => n.NTC_ID);

            // Optional fields (nullable)
            builder.Property(n => n.Description)
                   .HasMaxLength(500)  // Set max length if necessary
                   .IsRequired(false); // Specify that it's nullable
           

            builder.Property(n => n.AR_Description)
                   .HasMaxLength(500)  // Set max length if necessary
                   .IsRequired(false); // Specify that it's nullable
            builder.Property(n => n.ReqDate)
                    .IsRequired(false); // Specify that it's nullable

            // Foreign key relationship configuration
            builder.HasOne(n => n.User)
                   .WithMany() // Specify navigation property on Users if needed, e.g., .WithMany(u => u.NotificationHistories)
                   .HasForeignKey(n => n.UserId)
                   .IsRequired(false); // Specify that this relationship is optional (nullable UserId)

            // Configure the UserId column
            builder.Property(n => n.UserId)
                   .IsRequired(false); // It's nullable because of the relationship

        }
    }
}
