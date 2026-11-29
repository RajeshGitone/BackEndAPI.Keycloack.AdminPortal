using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class CreateLookup_HeaderDto
    {
        public int? LookupType { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? MajorCat { get; set; }

        [StringLength(100)]
        public string? ArDescription { get; set; }

        [StringLength(100)]
        public string? ArMajorCat { get; set; }
    }
}
