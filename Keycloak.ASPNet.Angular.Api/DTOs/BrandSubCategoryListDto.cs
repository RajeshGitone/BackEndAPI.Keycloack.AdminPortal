namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class BrandSubCategoryListDto
    {
        public int BrandId { get; set; } // 'BrandId' field (nullable)

        public bool? IsActive { get; set; } // 'IsActive' field (nullable)
        public bool? IsGeneric { get; set; } // 'IsGeneric' field (nullable)

        public string? BrandCode { get; set; } // 'BrandCode' field (nullable, nvarchar)

        public bool? PinRedeemable { get; set; } // 'PinRedeemable' field (nullable)

        public string? Name { get; set; } // 'Name' field (nullable, nvarchar)

        public string? Logo { get; set; } // 'Logo' field (nullable, nvarchar)
        public string? ProductImage { get; set; } // 'ProductImage' field (nullable, nvarchar)

        public string? Country { get; set; } // 'Country' field (nullable, nvarchar)
        public string? CountryCode { get; set; } // 'CountryCode' field (nullable, nvarchar)

        public int? ValidityInMonths { get; set; } // 'ValidityInMonths' field (nullable, int)

        public bool? VariableAmount { get; set; } // 'VariableAmount' field (nullable)

        public string? Tagline { get; set; } // 'Tagline' field (nullable, nvarchar)
        public string? Description { get; set; } // 'Description' field (nullable, nvarchar)

        public string? BrandAcceptedCurrency { get; set; } // 'BrandAcceptedCurrency' field (nullable, nvarchar)

        public string? RedemptionType { get; set; } // 'RedemptionType' field (nullable, nvarchar)
        public string? redemption_instructions { get; set; } // 'RedemptionInstructions' field (nullable, nvarchar)

        public string? DetailUrl { get; set; } // 'DetailUrl' field (nullable, nvarchar)
        public string? LocationUrl { get; set; } // 'LocationUrl' field (nullable, nvarchar)

        public string? Denominations { get; set; } // 'Denominations' field (nullable, nvarchar)

        public DateTime? Modified_Dt { get; set; } // 'Modified_Dt' field (nullable, datetime2)

        public string? Category { get; set; } // 'Category' field (nullable, nvarchar)
    }
}
