using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class UsersConfiguration : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.ToTable("Users");

            // Configure primary key
            builder.HasKey(u => u.UserId);

            // Configure properties
            builder.Property(u => u.UserId)
                .IsRequired();

            builder.Property(u => u.AccountID)
                .IsRequired(false);

            builder.Property(u => u.CustType)
                .IsRequired(false);
            builder.Property(u => u.UserName)
                .HasMaxLength(255)
                .IsRequired(false);
            builder.Property(u => u.Password)
                .HasMaxLength(255)
                .IsRequired(false);
            builder.Property(u => u.ConfirmPassword)
                .HasMaxLength(255)
                .IsRequired(false);
            builder.Property(u => u.UserType)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.ReqType)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.ReqSubType)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.CollectorType)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.FullName)
                .HasMaxLength(255)
                .IsRequired(false);
            builder.Property(u => u.CRNo)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.TaxNo)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.Contact1)
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(u => u.Contact2).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.UType).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.IsActive).IsRequired(false);
            builder.Property(u => u.IsApproved).IsRequired(false);
            builder.Property(u => u.IsConnect).IsRequired(false);
            builder.Property(u => u.Gender).HasMaxLength(10).IsRequired(false);
            builder.Property(u => u.DOB).IsRequired(false);
            builder.Property(u => u.CityID).IsRequired(false);
            builder.Property(u => u.Country).HasMaxLength(100).IsRequired(false);
            builder.Property(u => u.Phone).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.AppPassword).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.PasswordSalt).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.Email).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.VehNo).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.DriverName).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.Photo).IsRequired(false);
            builder.Property(u => u.Photo1).IsRequired(false);
            builder.Property(u => u.Created_By).IsRequired(false);
            builder.Property(u => u.Created_DateTime).IsRequired(false);
            builder.Property(u => u.Updated_By).IsRequired(false);
            builder.Property(u => u.Updated_DatetTime).IsRequired(false);
            builder.Property(u => u.Area).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.Zone).HasMaxLength(100).IsRequired(false);
            builder.Property(u => u.Latitude).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.Longitude).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.TotalRewards).IsRequired(false);
            builder.Property(u => u.ZoneID).IsRequired(false);
            builder.Property(u => u.NotificationToken).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.CompletedRequests).IsRequired(false);
            builder.Property(u => u.Address1).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.Address2).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.PhotoFileName).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.PhotoContentType).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.FileName).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.PhotoLength).IsRequired(false);
            builder.Property(u => u.Commission).IsRequired(false);
            builder.Property(u => u.Total_Amount).IsRequired(false);
            builder.Property(u => u.Large_Comm).IsRequired(false);
            builder.Property(u => u.Org_Comm).IsRequired(false);
            builder.Property(u => u.CDM_Comm).IsRequired(false);
            builder.Property(u => u.Heading).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.IBAN).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.BankName).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.GrpName).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.TestPassword).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.TestDate).IsRequired(false);
            builder.Property(u => u.Lang).HasMaxLength(10).IsRequired(false);
            builder.Property(u => u.LegalYN).IsRequired(false);
            builder.Property(u => u.UPIID).HasMaxLength(100).IsRequired(false);
            builder.Property(u => u.Ans1).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.Ans2).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.ReasonReject).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.SupplierId).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.SupplierNumber).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.SupplierOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.IsSupplierCreation).IsRequired(false);
            builder.Property(u => u.IsSiteCreation).IsRequired(false);
            builder.Property(u => u.IsAddressCreation).IsRequired(false);
            builder.Property(u => u.ISAssignmentCreation).IsRequired(false);
            builder.Property(u => u.SupplierAddressOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.SupplierSiteOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.SupplierAssignmentOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.DoorNo).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.FloorNo).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.Street).HasMaxLength(255).IsRequired(false);
            builder.Property(u => u.QrCodePath).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.RequestorType).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.ScheduleDate).IsRequired(false);
            builder.Property(u => u.InspectorRemarks).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.QrCode).HasMaxLength(500).IsRequired(false);
            builder.Property(u => u.ExternaBankAccMappingAPIOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.ExternalPayeeAPIOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.InstrumentAPIOracleData).HasMaxLength(1000).IsRequired(false);
            builder.Property(u => u.OralceBankAccountId).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.OralcePayeeId).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.OralceSupplierPartyId).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.IsAdult).IsRequired(false);
            builder.Property(u => u.TotalrewardPoints).IsRequired(false);
            builder.Property(u => u.AppVersion).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.MobileType).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.DeviceId).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.DeviceName).HasMaxLength(100).IsRequired(false);
            builder.Property(u => u.Iqama).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.DeActiveDateTime).IsRequired(false);
            builder.Property(u => u.ReferralCode).HasMaxLength(50).IsRequired(false);
            builder.Property(u => u.ReferredBy).IsRequired(false);

            // Configure relationships
            builder.HasOne(u => u.City)
                .WithMany()
                .HasForeignKey(u => u.CityID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(u => u.Zones)
                .WithMany()
                .HasForeignKey(u => u.ZoneID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(u => u.Boundaries)
                .WithOne()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
