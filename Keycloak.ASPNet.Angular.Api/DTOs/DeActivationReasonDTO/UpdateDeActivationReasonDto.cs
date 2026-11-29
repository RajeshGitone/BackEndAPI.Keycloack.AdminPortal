using System;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.DeActivationReasonDTO
{
    public class UpdateDeActivationReasonDto
    {
        [Required]
        public string Description { get; set; }

        public string? Ar_Description { get; set; }

        public bool? IsActive { get; set; }

        public int? CityId { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;
    }
}
