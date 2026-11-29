using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class UpdateCategoryDto
    {
        // Unique identifier for the category (required)
        public int CatId { get; set; }

        // Sequence number for ordering (optional)
        public int? Catseq { get; set; }

        // Description of the category (optional)
        public string? CatDesc { get; set; }

        // Arabic description of the category (optional)
        public string? ArCatDesc { get; set; }

        // Quote time for the category (optional)
        public decimal? QuoteTime { get; set; }

        // Customer commission (optional)
        public decimal? CustomerComm { get; set; }

        // Collection commission (optional)
        public decimal? CollComm { get; set; }

        // Buyer commission (optional)
        public decimal? BuyerComm { get; set; }

        // Distance associated with the category (optional)
        public decimal? Distance { get; set; }


        [Column("CityID")]
        public int? CityId { get; set; }

        // Name of the city associated with the category (optional)
        public string? CityName { get; set; }


        [Column("ZoneID")]
        public int? ZoneId { get; set; }
        // Name of the zone associated with the category (optional)
        public string? ZoneName { get; set; }

        // Indicates if the category is active (optional)

        public int? IsActive { get; set; }
        public int? TxnType { get; set; }

        public int? ReqLeadTime { get; set; }
        public decimal? CollectorPenaltyAmt { get; set; }

        public decimal? BusinessExtraHrs { get; set; }

        public int? CollPenaltyTimeoutInDays { get; set; }
    }
}
