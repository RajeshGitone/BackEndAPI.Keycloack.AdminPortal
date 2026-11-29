namespace Keycloak.ASPNet.Angular.Api.DTOs.RoleRequestTypeMappingDTO
{
    public class UpdateRoleRequestTypeMappingDto
    {
        public int SmartSortRoleId { get; set; }
        public int RequestTypeCityId { get; set; }
        public DateTime? ModifiedDateTime { get; set; } = DateTime.UtcNow;
    }
}
