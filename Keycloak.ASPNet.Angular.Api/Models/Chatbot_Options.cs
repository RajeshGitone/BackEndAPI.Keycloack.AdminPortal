using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Chatbot_Options
    {
        [Key]
        [Column("OptionId")]
        public int OptionId { get; set; }
        
        public Chatbot_Roles? chatbot_Roles { get; set; }
        
        [Column("RoleId")]
        public int? RoleID { get; set; }

        [Column("OptionName")]
        [StringLength(100)]
        public string? OptionName { get; set; }

        [Column("Ar_OptionName")]
        [StringLength(100)]
        public string? Ar_OptionName { get; set; }

        [Column("Hi_OptionName")]
        [StringLength(100)]
        public string? Hi_OptionName { get; set; }
    }
}