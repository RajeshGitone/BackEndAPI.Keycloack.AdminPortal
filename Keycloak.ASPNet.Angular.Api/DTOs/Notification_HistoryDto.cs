using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class Notification_HistoryDto
    {
        [Key]
        public long NTC_ID { get; set; }
        public string? Description { get; set; }
        public string? AR_Description { get; set; }
        public DateTime? ReqDate { get; set; }
        public int? UserId { get; set; }
        public string? FullName { get; set; }
        public string? ReqSubType { get; set; }
    }
}
