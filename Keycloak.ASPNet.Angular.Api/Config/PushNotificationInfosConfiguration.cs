using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class PushNotificationInfosConfiguration : IEntityTypeConfiguration<PushNotificationInfos>
    {
        public void Configure(EntityTypeBuilder<PushNotificationInfos> builder)
        {
            builder.HasKey(p => p.Id);

            // Set max length for Title and Description fields (adjust if needed)
            builder.Property(p => p.Title)
                .HasMaxLength(255);

            builder.Property(p => p.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(p => p.Ar_Title)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(p => p.Ar_Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(p => p.Remarks)
                .HasMaxLength(1000);

            // Mark NotificationKey as required and unique
            builder.Property(p => p.NotificationKey)
                .IsRequired(false)
                .HasMaxLength(255);

            // Set default values if needed
            builder.Property(p => p.ScreenNumber)
                .HasDefaultValue(1);

            // Configure UserType if needed (add more constraints or index)
            builder.Property(p => p.UserType)
                .IsRequired();

            // Configure other fields as needed based on requirements
            builder.Property(p => p.dataContent)
                .HasMaxLength(2000)
                .IsRequired(false);

        }
    }
}
