using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.IssueTrackTypesDTO
{
    public class CreateIssueTrackTypesDto
    {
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