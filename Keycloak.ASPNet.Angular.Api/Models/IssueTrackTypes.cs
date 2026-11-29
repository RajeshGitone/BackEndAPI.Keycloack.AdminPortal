using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class IssueTrackTypes
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public int IssueId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Ar_Name { get; set; }

        public DateTime? CreatedDateTime { get; set; }
    }
}
