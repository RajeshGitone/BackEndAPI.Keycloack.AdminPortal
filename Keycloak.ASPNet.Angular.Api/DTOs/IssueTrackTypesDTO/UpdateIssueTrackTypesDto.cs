using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.IssueTrackTypesDTO
{
    public class UpdateIssueTrackTypesDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int IssueId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Ar_Name { get; set; }

        public DateTime? CreatedDateTime { get; set; }  // Typically not updated, but can be included
    }
}