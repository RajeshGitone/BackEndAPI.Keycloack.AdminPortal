using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class BusinessHoursDto
    {

        public long Id { get; set; }
        public int? UserId { get; set; }
        //public Users? Users { get; set; }
        
        public string? FullName { get; set; }
        [StringLength(200)]
        [Required]
        public string? DayOfWeek { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public bool? IsWorkingDay { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
    }
}
