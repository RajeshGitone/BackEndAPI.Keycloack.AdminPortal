using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class Chatbot_OptionsDto
    {
        public int OptionId { get; set; }

        public int? RoleID { get; set; }

        public string? RoleName { get; set; }

        public string? OptionName { get; set; }

        public string? Ar_OptionName { get; set; }

        public string? Hi_OptionName { get; set; }
    }
}
