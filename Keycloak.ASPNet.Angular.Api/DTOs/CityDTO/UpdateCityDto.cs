using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.DTOs.CityDTO
{
    public class UpdateCityDto
    {
        public string CityName { get; set; }
        public string? ArCityName { get; set; }

        public string? SubAdministrativeArea { get; set; }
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