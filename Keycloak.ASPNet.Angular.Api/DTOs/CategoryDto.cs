using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class CategoryDto
    {
        public int CatId { get; set; } // Unique identifier for the category
        public int? Catseq { get; set; } // Optional sequence number for ordering
        public string? CatDesc { get; set; } // Description of the category
        public string? ArCatDesc { get; set; } // Arabic description of the category
        public decimal? QuoteTime { get; set; } // Quote time for the category
        public decimal? CustomerComm { get; set; } // Customer commission
        public decimal? CollComm { get; set; } // Collection commission
        public decimal? BuyerComm { get; set; } // Buyer commission
        public decimal? Distance { get; set; } // Distance associated with the category


        [Column("CityID")]
        public int? CityId { get; set; }
        public string? CityName { get; set; } // Identifier for the associated city Name


        [Column("ZoneID")]
        public int? ZoneId { get; set; }
        public string? ZoneName { get; set; } // Identifier for the associated city Name
        public int? IsActive { get; set; } // Indicates if the category is active

        public int ReqLeadTime { get; set; }

        public decimal? CollectorPenaltyAmt { get; set; }

        public decimal? BusinessExtraHrs { get; set; }

        public int? CollPenaltyTimeoutInDays { get; set; }
    }
}