namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class RatingDto
    {
        public int RatingId { get; set; }
        public long? ReqId { get; set; }
        public long? CollectorId { get; set; }
        public long? RatingValue { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UpdatedBy { get; set; }
        public string? RequestorName_Readonly { get; set; }
        public string? Reqseq_Readonly { get; set; }
        public string? CollectorName_Readonly { get; set; }
        public int? UserID_Readonly { get; set; }
        public int? CityID_Readonly { get; set; }
    }
}
