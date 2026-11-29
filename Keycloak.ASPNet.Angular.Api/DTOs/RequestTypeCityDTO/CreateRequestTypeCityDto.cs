namespace Keycloak.ASPNet.Angular.Api.DTOs.RequestTypeCityDTO
{
    public class CreateRequestTypeCityDto
    {
        public int CityId { get; set; }
        public int? ZoneId { get; set; } = 0;
        public string? RequestType { get; set; }
        public string? RequestTypeKey { get; set; }
        public string? Ar_RequestType { get; set; }
        public int? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }=DateTime.UtcNow;

    }
}
