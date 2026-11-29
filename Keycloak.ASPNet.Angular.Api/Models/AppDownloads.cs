namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class AppDownloads
    {
        public int Id { get; set; } // This corresponds to the 'Id' column (primary key)

        public long? AndroidDownloadCount { get; set; } // Nullable bigint for AndroidDownloadCount

        public long? IosDownloadCount { get; set; } // Nullable bigint for IosDownloadCount

        public DateTime? CreatedDateTime { get; set; } // Nullable datetime for CreatedDateTime
    }
}