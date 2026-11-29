using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Dropoff_Locations
    {
        [Key]
        public int Loc_ID { get; set; }
      public DateTime LocDate { get; set; }
        [StringLength(50)]
      public string? StartTime { get; set; }
        [StringLength(50)]
      public string? EndTime { get; set; }
        [StringLength(50)]
      public string? LocDay { get; set; }
        [StringLength(150)]
      public string? LocationName { get; set; }
        [StringLength(500)]
      public string? LocAddr { get; set; }
        [Column(TypeName ="numeric(18,6)")]
      public decimal Latitude { get; set; }
        [Column(TypeName ="numeric(18,6)")]
      public decimal Longitude { get; set; }
      public int? UserID { get; set; }
      public int? ZoneID { get; set; } 
      public int? CityID { get; set; }
        [StringLength(150)]
      public string? CreatedBy { get; set; }
      public DateTime? CreatedDateTime { get; set; }
        [StringLength(150)]
      public string? UpdatedBy { get; set; }
      public DateTime? UpdatedDateTIme { get; set; }
      public int? IsActive { get; set; }
        [StringLength(1000)]
      public string? Address { get; set; }
        [StringLength(50)]
      public string? City { get; set; }
        [StringLength(50)]
      public string? Region { get; set; }
        [StringLength(50)]
      public string? PostalCode { get; set; }
        [StringLength(50)]
      public string? Country { get; set; }
        [StringLength(1000)]
      public string? AR_Address { get; set; }
        [StringLength(50)]
      public string? AR_LocDay { get; set; }
        [StringLength(150)]
      public string? AR_LocationName { get; set; }

    }
}
