using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class CityDto
    {
        [Key]
        public int CityId { get; set; } // Use CityId as the primary key

        [StringLength(100)]
        public string? CityName { get; set; }

        [StringLength(200)]
        public string? ArCityName { get; set; }

        [StringLength(100)]
        public string? SubAdministrativeArea { get; set; }

        [StringLength(200)]
        public string? ArSubAdministrativeArea { get; set; }

        public int? IsActive { get; set; }

        public int? SchDuration { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }

        public string? PolygonalArea { get; set; }

        public string? ReqFormat_RCPrefix { get; set; }

        public string? INVFormat_INVPrefix { get; set; }

        public decimal? OTPExpireLimitInMinutes { get; set; }
    }
}
