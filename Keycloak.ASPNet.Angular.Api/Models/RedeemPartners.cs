using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class RedeemPartners
    {
        [Key]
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

        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }

        public City? City { get; set; }
        public int? CityID { get; set; }

        public Zones? Zones { get; set; }
        public int? ZoneID { get; set; }

        public int? IsEnabled { get; set; }

        public string? RedeemKey { get; set; }
    }

}