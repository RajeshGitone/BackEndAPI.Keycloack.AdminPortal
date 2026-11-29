using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    [Table("BusinessSchedules")]
    public class BusinessHours
    {
        [Key]
        public long Id { get; set; }
        public int? UserId { get; set; }
        public Users? Users { get; set; }

        [StringLength(200)]  // Ensuring the length is appropriate for days of the week
        [Required]
        public string? DayOfWeek { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        [Required]
        public bool? IsWorkingDay { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }

    }
}
