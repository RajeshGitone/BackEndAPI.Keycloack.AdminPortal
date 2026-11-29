namespace Keycloak.ASPNet.Angular.Api.DTOs.ChatBot
{
    public class ChatbotMessageDto
    {
        public int MessageId { get; set; }
        public string? MessageType { get; set; }
        public string? Message { get; set; }
        public string? Ar_Message { get; set; }
        public string? Hi_Message { get; set; }
    }
}
