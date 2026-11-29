using System;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class DeActivationReasonDto
    {
        public int Id { get; set; }

        public string Description { get; set; }

        public string? Ar_Description { get; set; }

        public bool? IsActive { get; set; }

        public int? CityId { get; set; }

        public string? CityName { get; set; }  // You can optionally include the city's name

        public DateTime? CreatedDateTime { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDateTime { get; set; }

        public string? ModifiedBy { get; set; }
    }
}
