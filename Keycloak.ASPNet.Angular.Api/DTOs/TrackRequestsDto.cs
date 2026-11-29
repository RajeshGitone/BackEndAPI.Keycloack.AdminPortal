using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class TrackRequestsDto
    {
        [Key]
        public int Id { get; set; }            // Auto-generated ID
        public long? RequestId { get; set; }   // Nullable bigint field
        public int? StatusId { get; set; }     // Nullable int field
        public string? ChStatus { get; set; } // Nullable StatusInfo field
        public DateTime? ChangedDateTime { get; set; } // Nullable DateTime
    }
}
