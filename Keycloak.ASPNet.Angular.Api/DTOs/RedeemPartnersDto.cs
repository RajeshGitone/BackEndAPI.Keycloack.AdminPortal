using System;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class RedeemPartnersDto
    {
        [Required]
        public long ConvID { get; set; }

        [StringLength(50)]
        public string? RedeemType { get; set; }

        [StringLength(200)]
        public string? PartnerName { get; set; }

        [StringLength(200)]
        public string? AR_PartnerName { get; set; }

        [StringLength(50)]
        public string? Points { get; set; }

        [StringLength(50)]
        public string? Amount { get; set; }

        public string? Photo { get; set; }

        [StringLength(150)]
        public string? PhotoFileName { get; set; }

        [StringLength(150)]
        public string? PhotoContentType { get; set; }

        public int? PhotoLength { get; set; }

        [StringLength(150)]
        public string? FileName { get; set; }

        public DateTime? ExpiryDate { get; set; }

        // Optionally, you could have City and Zones as simple IDs in the DTO.
        public int? CityID { get; set; }
        public int? ZoneID { get; set; }
        public string? ZoneName { get; set; }
        public string? CityName { get; set; }
        public int? IsEnabled { get; set; }

        [StringLength(100)]
        public string? RedeemKey { get; set; }
    }
}
