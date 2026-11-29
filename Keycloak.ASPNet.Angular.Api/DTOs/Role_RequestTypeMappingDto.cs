using System;

using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class Role_RequestTypeMappingDto
    {
        public int Id { get; set; }

        public string? SmartSortRoleName { get; set; }

        public string? RequestTypeCityName { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public DateTime? ModifiedDateTime { get; set; }
    }
}
