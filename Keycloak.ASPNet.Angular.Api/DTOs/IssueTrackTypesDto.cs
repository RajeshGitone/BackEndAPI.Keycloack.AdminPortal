using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class IssueTrackTypesDto
    {
        public int Id { get; set; }

        public int IssueId { get; set; }

        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Ar_Name { get; set; }

        public DateTime? CreatedDateTime { get; set; }
    }
}