using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class RequestTypeCity
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        public int CityId { get; set; }
        public City? City { get; set; }
        public int? ZoneId { get; set; }
        public Zones? Zones { get; set; }
        public string? RequestType { get; set; }
        public string? RequestTypeKey { get; set; }
        
        [Column("AR_RequestType")]
        public string? Ar_RequestType { get; set; }
        public int? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        
    }
}