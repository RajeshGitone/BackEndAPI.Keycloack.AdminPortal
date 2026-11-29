namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class UpdateSmartSortRoleDto
    {
        public int Id { get; set; } // The unique identifier of the role
        public string? UserType { get; set; } // The user type for the role
        public string? ReqSubType { get; set; } // The request sub-type for the role
        public string? RoleName { get; set; } // The name of the role in English
        public string? Ar_RoleName { get; set; } // The name of the role in Arabic
        public string? Description { get; set; } // The description of the role
        public string? Ar_Description { get; set; } // The description of the role in Arabic
        public string? RoleKey { get; set; } // The key that identifies the role
        public DateTime? CreatedDateTime { get; set; } // The date and time the role was created
        public string? CreatedBy { get; set; } // The creator of the role
        public int? SavedAddressLimit { get; set; } // The saved address limit for the role
        public bool? IsActive { get; set; }
        public int CityId { get; set; } // The ID of the associated city
       
    }
}
