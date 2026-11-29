using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class RecycleCollectionCenterConfiguration : IEntityTypeConfiguration<RecycleCollectionCenter>
    {
        public void Configure(EntityTypeBuilder<RecycleCollectionCenter> builder)
        {
            // Table name (RecycleCollectionCenters)
            builder.ToTable("RecycleCollectionCenter");

            // Primary key
            builder.HasKey(r => r.No); // `No` is the primary key

            // Properties
            builder.Property(r => r.No)
                .IsRequired(); // `No` is required as it's the primary key

            builder.Property(r => r.Seq)
                .IsRequired(); // `Seq` is required

            builder.Property(r => r.UserID)
                .IsRequired(); // `UserID` is required

            builder.Property(r => r.District)
                .HasMaxLength(200) // Maximum length for District
                .IsRequired(false); // `District` is nullable

            builder.Property(r => r.Address1)
                .HasMaxLength(1000) // Maximum length for Address1
                .IsRequired(false); // `Address1` is nullable

            builder.Property(r => r.ReqType)
                .HasMaxLength(50) // Maximum length for ReqType
                .IsRequired(false); // `ReqType` is nullable

            builder.Property(r => r.ReqSubType)
                .HasMaxLength(50) // Maximum length for ReqSubType
                .IsRequired(false); // `ReqSubType` is nullable

            builder.Property(r => r.FullName)
                .HasMaxLength(200) // Maximum length for FullName
                .IsRequired(false); // `FullName` is nullable

            builder.Property(r => r.Email)
                .HasMaxLength(128) // Maximum length for Email
                .IsRequired(false); // `Email` is nullable

            builder.Property(r => r.CityID)
                .IsRequired(); // `CityID` is required

            builder.Property(r => r.CityName)
                .HasMaxLength(100) // Maximum length for CityName
                .IsRequired(false); // `CityName` is nullable

            builder.Property(r => r.Country)
                .HasMaxLength(50) // Maximum length for Country
                .IsRequired(false); // `Country` is nullable

            builder.Property(r => r.Phone)
                .HasMaxLength(50) // Maximum length for Phone
                .IsRequired(false); // `Phone` is nullable

            builder.Property(r => r.DOB)
                .IsRequired(false); // `DOB` is nullable

            builder.Property(r => r.CRNo)
                .HasMaxLength(50) // Maximum length for CRNo
                .IsRequired(false); // `CRNo` is nullable

            builder.Property(r => r.TaxNo)
                .HasMaxLength(50) // Maximum length for TaxNo
                .IsRequired(false); // `TaxNo` is nullable

            builder.Property(r => r.UserStatus)
                .HasMaxLength(8) // Maximum length for UserStatus
                .IsRequired(); // `UserStatus` is required

            builder.Property(r => r.AvailableStatus)
                .HasMaxLength(7) // Maximum length for AvailableStatus
                .IsRequired(); // `AvailableStatus` is required

            builder.Property(r => r.Photo1)
                .IsRequired(false); // `Photo1` is nullable

            builder.Property(r => r.Photo1FileName)
                .HasMaxLength(150) // Maximum length for Photo1FileName
                .IsRequired(false); // `Photo1FileName` is nullable

            builder.Property(r => r.Photo1ContentType)
                .HasMaxLength(150) // Maximum length for Photo1ContentType
                .IsRequired(false); // `Photo1ContentType` is nullable

            builder.Property(r => r.Photo1Length)
                .IsRequired(false); // `Photo1Length` is nullable

            builder.Property(r => r.Latitude)
                .HasMaxLength(50) // Maximum length for Latitude
                .IsRequired(false); // `Latitude` is nullable

            builder.Property(r => r.Longitude)
                .HasMaxLength(50) // Maximum length for Longitude
                .IsRequired(false); // `Longitude` is nullable

            // Indexes (optional)
            // You can add indexes for properties that might require faster search operations
            // For example, if you often search by `UserID`, you can add an index:
            builder.HasIndex(r => r.UserID); // Example: Adding an index on `UserID`
        }
    }
}
