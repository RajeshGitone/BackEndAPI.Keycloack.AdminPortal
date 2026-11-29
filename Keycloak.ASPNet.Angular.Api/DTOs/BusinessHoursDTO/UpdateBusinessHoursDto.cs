using System;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.BusinessHoursDTO
{
    public class UpdateBusinessHoursDto
    {
        public long Id { get; set; }
        public int? UserId { get; set; }
        //public Users? Users { get; set; }
        public string? Fullname { get; set; }
        public string? DayOfWeek { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public bool? IsWorkingDay { get; set; }
        //public DateTime CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;

        //[Required]
        //public long Id { get; set; }  // The ID is required for updating the business schedule entry
        //[Required]
        //public int? UserId { get; set; }  // UserId must be passed for update
        //[StringLength(200)]  // Ensuring the length is appropriate for days of the week
        //public string? DayOfWeek { get; set; }
        //[StringLength(10)]  // Ensuring the time format remains valid
        //public string? StartTime { get; set; }
        //[StringLength(10)]  // Ensuring the time format remains valid
        //public string? EndTime { get; set; }
        //public bool? IsWorkingDay { get; set; }
        //public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;  // Defaults to the current date and time for updates
    }
}
