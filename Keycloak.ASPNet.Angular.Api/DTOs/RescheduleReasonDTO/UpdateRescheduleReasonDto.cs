namespace Keycloak.ASPNet.Angular.Api.DTOs.RescheduleReasonDTO
{

    public class UpdateRescheduleReasonDto
    {
        public int LineId { get; set; } // Unique identifier for the line

        public string Category { get; set; } // Category of the reschedule reason

        public string ReqCategory { get; set; } // Requested category for the reschedule reason

        public string Description { get; set; } // Description of the reschedule reason

        public string AR_Description { get; set; } // Arabic description of the reschedule reason

        public string CatDesc { get; set; } // Category description of the reschedule reason

        public string UserType { get; set; } // Type of user associated with the reschedule reason
    }
}
