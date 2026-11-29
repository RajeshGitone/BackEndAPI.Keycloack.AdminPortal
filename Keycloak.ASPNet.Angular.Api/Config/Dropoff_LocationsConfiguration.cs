using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class Dropoff_LocationsConfiguration : IEntityTypeConfiguration<Dropoff_Locations>
    {
        public void Configure(EntityTypeBuilder<Dropoff_Locations> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("Dropoff_Locations");

            // Primary key
            builder.HasKey(d => d.Loc_ID);

            // Properties
            builder.Property(d => d.LocDate);
                //.IsRequired(false);

            builder.Property(d => d.StartTime)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.EndTime)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.LocDay)
                    .HasMaxLength(50)
                    .IsRequired(false);

            builder.Property(d => d.LocationName)
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(d => d.LocAddr)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(d => d.Latitude)
                .HasColumnType("decimal(18,6)");

            builder.Property(d => d.Longitude)
                .HasColumnType("decimal(18,6)");

            builder.Property(d => d.UserID)
                .IsRequired(false);

            builder.Property(d => d.ZoneID)
                .IsRequired(false);

            builder.Property(d => d.CityID)
                .IsRequired(false);

            builder.Property(d => d.CreatedBy)
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(d => d.CreatedDateTime)
                .IsRequired(false);

            builder.Property(d => d.UpdatedBy)
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(d => d.UpdatedDateTIme)
                .IsRequired(false);

            builder.Property(d => d.IsActive)
                .IsRequired(false);

            builder.Property(d => d.Address)
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(d => d.City)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.Region)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.PostalCode)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.Country)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.AR_Address)
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(d => d.AR_LocDay)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(d => d.AR_LocationName)
                .HasMaxLength(150)
                .IsRequired(false);
    }
    }
}
