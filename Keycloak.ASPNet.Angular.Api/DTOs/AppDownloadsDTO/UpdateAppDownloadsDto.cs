namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class UpdateAppDownloadsDto
    {
        public int Id { get; set; } // Required to identify the record being updated

        public long? AndroidDownloadCount { get; set; } // Nullable for AndroidDownloadCount, can be omitted if not updating

        public long? IosDownloadCount { get; set; } // Nullable for IosDownloadCount, can be omitted if not updating

        public DateTime? CreatedDateTime { get; set; } // Nullable for CreatedDateTime, can be omitted if not updating
    }
}
