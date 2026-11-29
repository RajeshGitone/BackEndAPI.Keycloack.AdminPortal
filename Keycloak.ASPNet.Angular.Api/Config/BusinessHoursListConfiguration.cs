using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BusinessHoursListConfiguration : IEntityTypeConfiguration<BusinessHoursList>
    {
        public void Configure(EntityTypeBuilder<BusinessHoursList> builder)
        {
            // Map to the View_BusinessSchedule view
            builder.ToView("View_BusinessSchedule");

            // Define the properties and their configurations
            builder.Property(e => e.UserId)
                .IsRequired(false);  // Nullable field, hence not required

            builder.Property(e => e.FullName)
                .HasMaxLength(200)  // Maximum length for FullName (nvarchar(200))
                .IsRequired(false);  // Nullable field, hence not required

            builder.Property(e => e.CityName)
                .HasMaxLength(100)  // Maximum length for CityName (nvarchar(100))
                .IsRequired(false);  // Nullable field, hence not required

            builder.Property(e => e.DayOfWeek)
                .HasMaxLength(20)  // Maximum length for DayOfWeek (nvarchar(20))
                .IsRequired(false);  // Nullable field, hence not required

            builder.Property(e => e.StartTime)
                .HasMaxLength(50)  // Maximum length for StartTime (nvarchar(50))
                .IsRequired(false);  // Nullable field, hence not required

            builder.Property(e => e.EndTime)
                .HasMaxLength(50)  // Maximum length for EndTime (nvarchar(50))
                .IsRequired(false);  // Nullable field, hence not required

            builder.Property(e => e.IsWorkingDay)
                .IsRequired(false);  // Nullable bit field, hence not required
        }
    }
}
