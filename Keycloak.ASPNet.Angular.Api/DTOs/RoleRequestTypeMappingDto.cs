using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class RoleRequestTypeMappingDto
    {
        public int Id { get; set; }

        //public SmartSort_Roles? SmartSort_Roles { get; set; }

        //[ForeignKey("SmartSort_Roles")]
        public int SmartSortRoleId { get; set; }
        public string? RoleName { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }

        //public RequestTypeCity? RequestTypeCity { get; set; }

        //[ForeignKey("RequestType_City")]
        public int RequestTypeCityId { get; set; }
        public string RequestTypeCityName { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public DateTime? ModifiedDateTime { get; set; }
    }
}
