namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class CreateCategoryDto
    {
      
        // Sequence number for ordering (optional)
        public int? Catseq { get; set; }=1;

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

        public int CityId { get; set; }

        // Name of the city associated with the category (optional)
        public string? CityName { get; set; }

        // Name of the zone associated with the category (optional)
        public int ZoneId { get; set; }

        public string? ZoneName { get; set; }

        // Indicates if the category is active (defaulted to 1 if not provided)
        public int? IsActive { get; set; } = 1;  // Default to active
        public int? TxnType { get; set; } = 2;

        public int? ReqLeadTime { get; set; }
        public decimal? CollectorPenaltyAmt { get; set; }

        public decimal? BusinessExtraHrs { get; set; }

        public int? CollPenaltyTimeoutInDays { get; set; }
    }
}
