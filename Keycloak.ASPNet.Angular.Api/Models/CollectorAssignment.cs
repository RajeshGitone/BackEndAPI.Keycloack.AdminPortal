using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class CollectorAssignment
    {
        [Key]
        public long AssignID { get; set; }  // bigint, auto-increment

        public DateTime? Sch_Date { get; set; }  // nullable datetime

        [StringLength(50)] // varchar(50)
        public string? Sch_Time { get; set; }
        public int? CollectorID { get; set; }  // nullable int
        public Users? Collector { get; set; }
        public int? ZoneID { get; set; }  // nullable bigint
        public Zones? Zones { get; set; }
        public long? ReqID { get; set; }  // nullable bigint

        [StringLength(50)] // varchar(50)
        public string CollectorName { get; set; }
        public int? isSubmitted { get; set; }  // nullable int
        public int? Selected { get; set; }  // nullable int

        //public decimal? Lat { get; set; }  // nullable decimal
        //public decimal? Longt { get; set; }  // nullable decimal
        //public decimal? Qt_Amt { get; set; }  // nullable decimal

        public decimal? User_Amount { get; set; }  // nullable decimal
        public int? BuyerID { get; set; }  // nullable int
        public string? NotificationToken { get; set; }  // nullable text (nvarchar(max))
    }
}
