namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class UpdateRejectedReasonsDto
    {
        public decimal LineID { get; set; } // Unique identifier for the rejected reason (to identify the record to update)

        public string Category { get; set; } // Category of the rejected reason

        public string ReqCategory { get; set; } // Required category

        public string Description { get; set; } // Description of the rejected reason

        public string AR_Description { get; set; } // Arabic description of the rejected reason

        public string CatDesc { get; set; } // Category description (possibly a more detailed description)

        public int ValueID { get; set; } // Value identifier associated with the rejected reason

        public string UserType { get; set; } // Type of user associated with the rejected reason

        public string ApplicableFor { get; set; } // Applicability for the rejected reason (e.g., "All", "Specific", etc.)
    }
}
