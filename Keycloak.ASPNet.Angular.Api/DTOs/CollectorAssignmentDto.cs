using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class CollectorAssignmentDto
    {
        public long AssignID { get; set; }  // bigint, auto-increment
        public DateTime? Sch_Date { get; set; }  // nullable datetime
        public string? Sch_Time { get; set; }
        public int? CollectorID { get; set; }  // nullable int
        public string? FullName { get; set; }
        public int? ZoneID { get; set; }  // nullable bigint
        public string? ZoneName { get; set; }
        public long? ReqID { get; set; }  // nullable bigint
        public string? CollectorName { get; set; }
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
