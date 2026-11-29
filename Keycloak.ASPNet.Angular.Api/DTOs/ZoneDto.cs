using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class ZoneDto
    {
        public int ZoneId { get; set; } // Primary key for the Zone
        public string? ZoneName { get; set; } // Name of the zone
        public string? ArZoneName { get; set; } // Arabic name of the zone
        public string? Area { get; set; } // Area of the zone
        public string? AreaSize { get; set; } // Size of the area
        public string? Lat { get; set; } // Latitude
        public string? Long { get; set; } // Longitude
        public int CityId { get; set; } // Foreign key to City
        public string? CityName { get; set; } // Foreign key to City
        public string? Description { get; set; } // Description of the zone
        public string? Starttime { get; set; } // Start time for the zone
        public string? Endtime { get; set; } // End time for the zone
        public int? IsActive { get; set; } // Status indicating if the zone is active
        public int? SchDuration { get; set; } // Duration of the schedule        
    }
}
