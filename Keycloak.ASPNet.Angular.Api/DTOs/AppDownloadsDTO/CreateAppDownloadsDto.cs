namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class CreateAppDownloadsDto
    {
        public long? AndroidDownloadCount { get; set; } // Nullable for AndroidDownloadCount

        public long? IosDownloadCount { get; set; } // Nullable for IosDownloadCount
        public DateTime? CreatedDateTime { get; set; }
    }
}
