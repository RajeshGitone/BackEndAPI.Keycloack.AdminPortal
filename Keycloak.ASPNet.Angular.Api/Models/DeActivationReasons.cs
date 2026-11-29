using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class DeActivationReasons
    {

        [Key]
        public int Id { get; set; }

        public string? Description { get; set; }

        public string? Ar_Description { get; set; }

        public bool? IsActive { get; set; }

        public City? City { get; set; }
        public int? CityId { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDateTime { get; set; }

        public string? ModifiedBy { get; set; }
    }
}
