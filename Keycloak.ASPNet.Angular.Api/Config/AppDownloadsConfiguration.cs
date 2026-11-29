using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class AppDownloadsConfiguration : IEntityTypeConfiguration<AppDownloads>
    {
        public void Configure(EntityTypeBuilder<AppDownloads> builder)
        {
            // Table name (AppDownloads)
            builder.ToTable("AppDownloads");

            // Primary key
            builder.HasKey(ad => ad.Id);

            // Properties

            builder.Property(ad => ad.Id)
                .IsRequired(); // Id is required as it is the primary key

            builder.Property(ad => ad.AndroidDownloadCount)
                .IsRequired(false); // AndroidDownloadCount is nullable (bigint in SQL)

            builder.Property(ad => ad.IosDownloadCount)
                .IsRequired(false); // IosDownloadCount is nullable (bigint in SQL)

            builder.Property(ad => ad.CreatedDateTime)
                .IsRequired(false); // CreatedDateTime is nullable (datetime2 in SQL)

            // Default value for CreatedDateTime (optional, if you want to auto-populate this)
            builder.Property(ad => ad.CreatedDateTime)
                .HasDefaultValueSql("GETDATE()"); // Use SQL function to set the default value as current date/time (optional)

            // Indexes (optional)
            // Example: You can add unique or non-unique indexes if necessary.
            // builder.HasIndex(ad => ad.AndroidDownloadCount); // Example: Add index for AndroidDownloadCount
            // builder.HasIndex(ad => ad.IosDownloadCount); // Example: Add index for IosDownloadCount

            // You can also specify the column length or type if needed, but in this case, these are integers and dates.
        }
    }
}
