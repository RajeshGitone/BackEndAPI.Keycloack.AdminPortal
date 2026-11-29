namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class BrandSubCategoryDto
    {
        public int BrandId { get; set; }
        public string? Name { get; set; }
        public string? BrandCode { get; set; }
        public int? ValidityInMonths { get; set; }
        public string? Tagline { get; set; }
        public string? BrandAcceptedCurrency { get; set; }
        public string? Category { get; set; }
        public string? Country { get; set; }
        public bool? IsActive { get; set; }
    }
}
