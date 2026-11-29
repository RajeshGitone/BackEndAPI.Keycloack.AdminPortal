using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.PushNotificationInfosDTO
{
    public class UpdatePushNotificationInfosDto
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public int ScreenNumber { get; set; }

        public int UserType { get; set; }

        public string? Ar_Description { get; set; }

        public string? Ar_Title { get; set; }

        public string? dataContent { get; set; }

        public string? Remarks { get; set; }

        [Required]
        public string NotificationKey { get; set; }
    }
}
