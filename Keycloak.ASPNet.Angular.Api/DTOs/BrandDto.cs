namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class BrandDto
    {
        public int? BrandId { get; set; } // Nullable to allow NULL values
        public string? BrandCode { get; set; } // nvarchar(max)
        public string? Name { get; set; } // nvarchar(max)
        public string? Tagline { get; set; } // nvarchar(max)
        public string? Country { get; set; } // nvarchar(max)
        public string? CountryCode { get; set; } // nvarchar(max)
        public int? ValidityInMonths { get; set; } // Nullable for NULL values
        public string? BrandAcceptedCurrency { get; set; } // nvarchar(max)
        public string? Description { get; set; } // nvarchar(max)
        public string? RedemptionType { get; set; } // nvarchar(max)
        public string? redemption_instructions { get; set; } // nvarchar(max)
        public string? Denominations { get; set; } // nvarchar(max)
        public string? Categories { get; set; } // nvarchar(max)
        public bool? IsActive { get; set; } // Nullable for NULL values (bit in SQL)
    }
}
