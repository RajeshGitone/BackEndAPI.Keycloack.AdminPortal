using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Users
    {
        public int UserId { get; set; }
        public long? AccountID { get; set; }
        public int? CustType { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? UserType { get; set; }
        public string? ReqType { get; set; }
        public string? ReqSubType { get; set; }
        public string? CollectorType { get; set; }
        public string? FullName { get; set; }
        public string? CRNo { get; set; }
        public string? TaxNo { get; set; }
        public string? Contact1 { get; set; }
        public string? Contact2 { get; set; }
        public string? UType { get; set; }
        public int? IsActive { get; set; }
        public int? IsApproved { get; set; }
        public int? IsConnect { get; set; }
        public string? Gender { get; set; }
        public DateTime? DOB { get; set; }
        public int? CityID { get; set; }
        public City? City { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? AppPassword { get; set; }
        public string? PasswordSalt { get; set; }
        public string? Email { get; set; }
        public string? VehNo { get; set; }
        public string? DriverName { get; set; }
        public string? Photo { get; set; }  // This is byte[] for varbinary
        public string? Photo1 { get; set; }
        public int? Created_By { get; set; }
        public DateTime? Created_DateTime { get; set; }
        public int? Updated_By { get; set; }
        public DateTime? Updated_DatetTime { get; set; }
        public string? Area { get; set; }
        public string? Zone { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public decimal? TotalRewards { get; set; }
        public int? ZoneID { get; set; }
        public Zones? Zones { get; set; }
        public string? NotificationToken { get; set; }
        public int? CompletedRequests { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? PhotoFileName { get; set; }
        public string? PhotoContentType { get; set; }
        public string? FileName { get; set; }
        public int? PhotoLength { get; set; }
        public decimal? Commission { get; set; }
        public decimal? Total_Amount { get; set; }
        public decimal? Large_Comm { get; set; }
        public decimal? Org_Comm { get; set; }
        public decimal? CDM_Comm { get; set; }
        public string? Heading { get; set; }
        public string? IBAN { get; set; }
        public string? BankName { get; set; }
        public string? GrpName { get; set; }
        public string? TestPassword { get; set; }
        public DateTime? TestDate { get; set; }
        public string? Lang { get; set; }
        public int? LegalYN { get; set; }
        public string? UPIID { get; set; }
        public string? Ans1 { get; set; }
        public string? Ans2 { get; set; }
        public string? ReasonReject { get; set; }
        public string? SupplierId { get; set; }
        public string? SupplierNumber { get; set; }
        public string? SupplierOracleData { get; set; }
        public bool? IsSupplierCreation { get; set; }
        public bool? IsSiteCreation { get; set; }
        public bool? IsAddressCreation { get; set; }
        public bool? ISAssignmentCreation { get; set; }
        public string? SupplierAddressOracleData { get; set; }
        public string? SupplierSiteOracleData { get; set; }
        public string? SupplierAssignmentOracleData { get; set; }
        public string? DoorNo { get; set; }
        public string? FloorNo { get; set; }
        public string? Street { get; set; }
        public string? QrCodePath { get; set; }
        public string? RequestorType { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public string? InspectorRemarks { get; set; }
        public string? QrCode { get; set; }
        public string? ExternaBankAccMappingAPIOracleData { get; set; }
        public string? ExternalPayeeAPIOracleData { get; set; }
        public string? InstrumentAPIOracleData { get; set; }
        public string? OralceBankAccountId { get; set; }
        public string? OralcePayeeId { get; set; }
        public string? OralceSupplierPartyId { get; set; }
        public bool? IsAdult { get; set; }
        public Double? TotalrewardPoints { get; set; }
        public string? AppVersion { get; set; }
        public string? MobileType { get; set; }
        public string? DeviceId { get; set; }
        public string? DeviceName { get; set; }
        public string? Iqama { get; set; }
        public DateTime? DeActiveDateTime { get; set; }
        public string? ReferralCode { get; set; }
        public int? ReferredBy { get; set; }

        [InverseProperty("Users")]
        public virtual ICollection<Boundary> Boundaries { get; set; } = new List<Boundary>();
    }
}