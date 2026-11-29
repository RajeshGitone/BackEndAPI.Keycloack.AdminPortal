using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Notification_History
    {
        [Key]
        public long NTC_ID { get; set; }
        public string? Description { get; set; }
        public string? AR_Description { get; set; }
        public DateTime? ReqDate { get; set; }
        public int? UserId { get; set; }
        public Users? User { get; set; }
    }
}
