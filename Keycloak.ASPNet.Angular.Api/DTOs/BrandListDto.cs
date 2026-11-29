using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class BrandListDto
    {
        public int Id { get; set; }  // Nullable integer for the Id
        public string? Name { get; set; }
        public int? Category_Count { get; set; }
    }
}
