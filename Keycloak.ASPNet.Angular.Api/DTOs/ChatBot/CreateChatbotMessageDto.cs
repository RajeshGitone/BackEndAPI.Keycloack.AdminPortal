using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.ChatBot
{
    public class CreateChatbotMessageDto
    {
        [Required]
        [StringLength(20)]
        public string? MessageType { get; set; }

        [Required]
        [StringLength(200)]
        public string? Message { get; set; }

        [StringLength(200)]
        public string? Ar_Message { get; set; }

        [StringLength(200)]
        public string? Hi_Message { get; set; }
    }
}
