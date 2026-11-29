using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.ZoneDTO
{
    public class UpdateZoneDto
    {
        public string? ZoneName { get; set; }

        public string? ArZoneName { get; set; }

        public string? Area { get; set; }

        public string? AreaSize { get; set; }

        public string? Lat { get; set; }

        public string? Long { get; set; }

        public int? CityId { get; set; }  // CityId can be updated, if needed

        public string? Description { get; set; }

        public string? Starttime { get; set; }

        public string? Endtime { get; set; }

        public int? IsActive { get; set; }

        public int? SchDuration { get; set; }

        public string? PolygonalArea { get; set; }

        // You may add other fields, such as image or other metadata, if necessary.
    }
}
