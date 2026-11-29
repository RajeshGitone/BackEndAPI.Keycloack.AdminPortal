using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class UsersDeviceVersionHistoryConfiguration : IEntityTypeConfiguration<UsersDeviceVersionHistory>
    {
        public void Configure(EntityTypeBuilder<UsersDeviceVersionHistory> builder)
        {
            builder.ToView("View_UsersDeviceVersionHistory");

            builder.Property(e => e.appversion)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(e => e.device)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(e => e.No_Of_Users)
                .IsRequired(false);
        }  
    }
}
