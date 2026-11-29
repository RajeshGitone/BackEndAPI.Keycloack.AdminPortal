using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Chatbot_Messages
    {
        [Key]
        [Column("MessageId")]
        public int MessageId { get; set; }

        [Column("MessageType")]
        [StringLength(20)]
        public string? MessageType { get; set; }

        [Column("Message")]
        [StringLength(200)]
        public string? Message { get; set; }

        [Column("Ar_Message")]
        [StringLength(200)]
        public string? Ar_Message { get; set; }


        [Column("Hi_Message")]
        [StringLength(200)]
        public string? Hi_Message { get; set; }
    }
}