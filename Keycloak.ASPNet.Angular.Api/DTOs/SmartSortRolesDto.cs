using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class SmartSortRolesDto
    {
        [Key]
        public int Id { get; set; } // Consider making this an int?
        public string? UserType { get; set; }
        public string? ReqSubType { get; set; }
        public string? RoleName { get; set; }
        public string? Ar_RoleName { get; set; }
        public string? Description { get; set; }
        public string? Ar_Description { get; set; }
        public string? RoleKey { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? CreatedBy { get; set; }
        public int? SavedAddressLimit { get; set; }
        public string? CityName { get; set; }
        public int? CityId { get; set; }
        public bool? IsActive { get; set; }
    }
}