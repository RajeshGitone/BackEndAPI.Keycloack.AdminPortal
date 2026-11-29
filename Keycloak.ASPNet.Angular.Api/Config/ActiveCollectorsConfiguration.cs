using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class ActiveCollectorsConfiguration : IEntityTypeConfiguration<ActiveCollectors>
    {
        public void Configure(EntityTypeBuilder<ActiveCollectors> builder)
        {
            builder.ToView("View_ActiveCollectors");

            //// Primary key configuration (if needed)
            //builder.HasKey(e => e.Seq); // Assuming Seq is the primary key

            //// Configure properties
            //builder.Property(e => e.Seq)
            //    .HasColumnName("Seq")
            //    .HasColumnType("int")
            //    .IsRequired(false);

            builder.Property(e => e.UserID)
                .HasColumnName("UserID")
                .HasColumnType("int")
                .IsRequired(false);

            builder.Property(e => e.ZoneID)
                .HasColumnName("ZoneID")
                .HasColumnType("int")
                .IsRequired(false);

            builder.Property(e => e.District)
                .HasColumnName("District")
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)")
                .IsRequired(false);

            builder.Property(e => e.Address1)
                .HasColumnName("Address1")
                .HasMaxLength(1000)
                .HasColumnType("nvarchar(1000)")
                .IsRequired(false);

            builder.Property(e => e.ReqType)
                .HasColumnName("ReqType")
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.ReqSubType)
                .HasColumnName("ReqSubType")
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.FullName)
                .HasColumnName("FullName")
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)")
                .IsRequired(false);

            builder.Property(e => e.Email)
                .HasColumnName("Email")
                .HasMaxLength(128)
                .HasColumnType("nvarchar(128)")
                .IsRequired(false);

            builder.Property(e => e.CityID)
                .HasColumnName("CityID")
                .HasColumnType("int")
                .IsRequired(false);

            builder.Property(e => e.CityName)
                .HasColumnName("CityName")
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)")
                .IsRequired(false);

            builder.Property(e => e.Country)
                .HasColumnName("Country")
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.Phone)
                .HasColumnName("Phone")
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.DOB)
                .HasColumnName("DOB")
                .HasColumnType("datetime")
                .IsRequired(false);

            builder.Property(e => e.CRNo)
                .HasColumnName("CRNo")
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.TaxNo)
                .HasColumnName("TaxNo")
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            builder.Property(e => e.UserStatus)
                .HasColumnName("UserStatus")
                .HasMaxLength(8)
                .HasColumnType("varchar(8)")
                .IsRequired(false);

            builder.Property(e => e.AvailableStatus)
                .HasColumnName("AvailableStatus")
                .HasMaxLength(7)
                .HasColumnType("varchar(7)")
                .IsRequired(false);

            //builder.Property(e => e.Photo1)
            //    .HasColumnName("Photo1")
            //    .HasColumnType("nvarchar(max)")
            //    .IsRequired(false);

            //builder.Property(e => e.Photo1FileName)
            //    .HasColumnName("Photo1FileName")
            //    .HasMaxLength(150)
            //    .HasColumnType("nvarchar(150)")
            //    .IsRequired(false);

            //builder.Property(e => e.Photo1ContentType)
            //    .HasColumnName("Photo1ContentType")
            //    .HasMaxLength(150)
            //    .HasColumnType("nvarchar(150)")
            //    .IsRequired(false);

            //builder.Property(e => e.Photo1Length)
            //    .HasColumnName("Photo1Length")
            //    .HasColumnType("int")
            //    .IsRequired(false);

            //builder.Property(e => e.Latitude)
            //    .HasColumnName("Latitude")
            //    .HasMaxLength(50)
            //    .HasColumnType("nvarchar(50)")
            //    .IsRequired(false);

            //builder.Property(e => e.Longitude)
            //    .HasColumnName("Longitude")
            //    .HasMaxLength(50)
            //    .HasColumnType("nvarchar(50)")
            //    .IsRequired(false);

            //builder.Property(e => e.Created_DateTime)
            //    .HasColumnName("Created_DateTime")
            //    .HasColumnType("datetime")
            //    .IsRequired(false);

        }
    }
}
