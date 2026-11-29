namespace Keycloak.ASPNet.Angular.Api.DTOs.Lookup_ValuesDTO
{
    public class UpdateLookUpValuesDto
    {
        public int ValueId { get; set; } // Unique identifier for the lookup value (required for update)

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
    }
}
