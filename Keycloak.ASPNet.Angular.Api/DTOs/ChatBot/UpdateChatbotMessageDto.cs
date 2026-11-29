using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.ChatBot
{
    public class UpdateChatbotMessageDto
    {
        public int MessageId { get; set; }

        public string? MessageType { get; set; }

        public string? Message { get; set; }

        public string? Ar_Message { get; set; }

        public string? Hi_Message { get; set; }
    }
}
