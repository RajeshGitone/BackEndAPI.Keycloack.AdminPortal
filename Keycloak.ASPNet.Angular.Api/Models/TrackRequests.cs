using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class TrackRequests
    {
        [Key]
        public int Id { get; set; }            // Auto-generated ID
        public long? RequestId { get; set; }   // Nullable bigint field
        public long? StatusId { get; set; }     // Nullable int field
        public StatusInfo? statusInfo { get; set; } // Nullable StatusInfo field
        public DateTime? ChangedDateTime { get; set; } // Nullable DateTime
    }
}
