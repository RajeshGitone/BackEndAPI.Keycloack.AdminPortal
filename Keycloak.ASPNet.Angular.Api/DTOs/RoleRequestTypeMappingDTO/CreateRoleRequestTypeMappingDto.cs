using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.DTOs.RoleRequestTypeMappingDTO
{
    public class CreateRoleRequestTypeMappingDto
    {
        public int SmartSortRoleId { get; set; }
        public int RequestTypeCityId { get; set; }
        public DateTime? CreatedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDateTime { get; set; } = DateTime.UtcNow;
    }
}
