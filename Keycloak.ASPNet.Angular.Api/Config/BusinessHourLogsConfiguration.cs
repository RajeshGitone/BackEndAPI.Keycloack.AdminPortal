using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BusinessHourLogsConfiguration : IEntityTypeConfiguration<BusinessHourLogs>
    {
        public void Configure(EntityTypeBuilder<BusinessHourLogs> builder)
        {
            builder.ToView("View_BusinessHourLogs");

            // Set primary key (if it's not automatically inferred)
            builder.HasKey(e => e.Id);

            // Column configurations for each property
            builder.Property(e => e.Id)
                .HasColumnName("Id")
                .HasColumnType("bigint")
                .IsRequired();

            builder.Property(e => e.UserID)
                .HasColumnName("UserID")
                .HasColumnType("int")
                .IsRequired();

            builder.Property(e => e.DayOfWeek)
                .HasColumnName("DayOfWeek")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false); // Allow null

            builder.Property(e => e.Action)
                .HasColumnName("Action")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false); // Allow null

            // Configure StartTime_OldVal and StartTime_NewVal as nvarchar(50)
            builder.Property(e => e.StartTime_OldVal)
                .HasColumnName("StartTime_OldVal")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.StartTime_NewVal)
                .HasColumnName("StartTime_NewVal")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            // Configure EndTime_OldVal and EndTime_NewVal as nvarchar(50)
            builder.Property(e => e.EndTime_OldVal)
                .HasColumnName("EndTime_OldVal")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.EndTime_NewVal)
                .HasColumnName("EndTime_NewVal")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            // Configure IsWorkingDay_OldVal and IsWorkingDay_NewVal as bit (nullable)
            builder.Property(e => e.IsWorkingDay_OldVal)
                .HasColumnName("IsWorkingDay_OldVal")
                .HasColumnType("bit")
                .IsRequired(false);

            builder.Property(e => e.IsWorkingDay_NewVal)
                .HasColumnName("IsWorkingDay_NewVal")
                .HasColumnType("bit")
                .IsRequired(false);

            // Configure CreatedDateTime as nullable datetime
            builder.Property(e => e.CreatedDateTime)
                .HasColumnName("CreatedDateTime")
                .HasColumnType("datetime")
                .IsRequired(false);

            // Configure ReqSubType_Readonly as nvarchar(50)
            builder.Property(e => e.ReqSubType_Readonly)
                .HasColumnName("ReqSubType_Readonly")
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            // Configure Name_Readonly as nvarchar(200)
            builder.Property(e => e.Name_Readonly)
                .HasColumnName("Name_Readonly")
                .HasColumnType("nvarchar(200)")
                .IsRequired(false);
        }
    }
}
