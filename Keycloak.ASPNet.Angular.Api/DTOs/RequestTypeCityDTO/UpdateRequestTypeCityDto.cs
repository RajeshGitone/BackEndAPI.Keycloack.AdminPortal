namespace Keycloak.ASPNet.Angular.Api.DTOs.RequestTypeCityDTO
{
    public class UpdateRequestTypeCityDto
    {
        public int CityId { get; set; }
        public int? ZoneId { get; set; }
        public string? RequestType { get; set; }
        public string? RequestTypeKey { get; set; }
        public string? Ar_RequestType { get; set; }
        public int? IsActive { get; set; }
        //public int? CreatedBy { get; set; }
        //public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }= DateTime.UtcNow;
       
    }
}
