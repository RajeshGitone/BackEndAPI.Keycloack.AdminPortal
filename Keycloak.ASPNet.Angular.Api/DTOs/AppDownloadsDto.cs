namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class AppDownloadsDto
    {
        public int Id { get; set; } // Id is included for reference

        public long? AndroidDownloadCount { get; set; } // Nullable for AndroidDownloadCount

        public long? IosDownloadCount { get; set; } // Nullable for IosDownloadCount

        public DateTime? CreatedDateTime { get; set; } // Nullable for CreatedDateTime
    }
}
