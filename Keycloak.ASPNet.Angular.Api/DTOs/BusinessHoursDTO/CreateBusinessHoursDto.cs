using System;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.BusinessHoursDTO
{
    public class CreateBusinessHoursDto
    {
        [Required]
        public int UserId { get; set; }  // UserId is required to associate with the user

        [Required]
        [StringLength(20)]  // Ensure the length of the day is appropriate (e.g., Monday, Tuesday, etc.)
        public string DayOfWeek { get; set; }

        [Required]
        [StringLength(10)]  // Time format like "HH:mm"
        public string StartTime { get; set; }

        [Required]
        [StringLength(10)]  // Time format like "HH:mm"
        public string EndTime { get; set; }

        [Required]
        public bool IsWorkingDay { get; set; }

        public DateTime? CreatedDateTime { get; set; } = DateTime.UtcNow;  // Defaults to current date and time
    }
}
