using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class BrandList
    {
        public int Id { get; set; }  // Nullable integer for the Id

        [MaxLength(255)]  // Example max length for name
        public string? Name { get; set; }
        public int? Category_Count { get; set; }  // Nullable integer for category count
    }
}
