namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class UpdateStatusInfoDto
    {
        public long StatusID { get; set; } // Unique identifier for the status

        public string? Category { get; set; } // Category of the status

        public string? ChStatus { get; set; } // Current status in English

        public string? AR_ChStatus { get; set; } // Current status in Arabic

        public string? CollStatus { get; set; } // Collection status in English

        public string? AR_CollStatus { get; set; } // Collection status in Arabic

        public string? BuyStatus { get; set; } // Buying status in English

        public string? AR_BuyStatus { get; set; } // Buying status in Arabic

        public int? StatusType { get; set; } // Type of status (nullable)

        public string? UserType { get; set; } // Type of user
    }
}
