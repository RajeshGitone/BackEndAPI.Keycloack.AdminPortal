namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class LookUpValuesDto
    {
        public int ValueId { get; set; } // Unique identifier for the lookup value

        public int? LookId { get; set; } // Lookup header ID

        public string? Description { get; set; } // Description in English

        public string? ArDescription { get; set; } // Description in Arabic

        public string? Category { get; set; } // Category for the lookup value

        public string? Agreement { get; set; } // Agreement for the lookup value

        public string? ArAgreement { get; set; } // Agreement in Arabic

        public string? ReqType { get; set; } // Request type

        public string? UserType { get; set; } // User type

        public int? IsContract { get; set; } // Flag indicating if it's a contract (nullable)

        public int? LegalCnt { get; set; } // Legal count (nullable)

        public string? CreatedBy { get; set; } // Created by user

        public DateTime? CreatedDateTime { get; set; } // Created timestamp

        public string? UpdatedBy { get; set; } // Updated by user

        public DateTime? UpdatedDateTime { get; set; } // Updated timestamp
    }
}
