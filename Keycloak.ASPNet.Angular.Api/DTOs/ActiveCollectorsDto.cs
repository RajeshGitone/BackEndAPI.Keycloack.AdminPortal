namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class ActiveCollectorsDto
    {
        //public int Seq { get; set; }
        public int? UserID { get; set; }
        public int? ZoneID { get; set; }
        public string? District { get; set; }
        public string? Address1 { get; set; }
        public string? ReqType { get; set; }
        public string? ReqSubType { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public int? CityID { get; set; }
        public string? CityName { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public DateTime? DOB { get; set; }
        public string? CRNo { get; set; }
        public string? TaxNo { get; set; }
        public string? UserStatus { get; set; }
        public string? AvailableStatus { get; set; }
        //public string Photo1 { get; set; } // You can use a byte[] type here if you want to store the photo data directly.
        //public string Photo1FileName { get; set; }
        //public string Photo1ContentType { get; set; }
        //public int? Photo1Length { get; set; }
        //public string Latitude { get; set; }
        //public string Longitude { get; set; }
        public DateTime? Created_DateTime { get; set; }
    }
}
