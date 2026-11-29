namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum AppDownloadsSortOption
    {
        // Sort by AndroidDownloadCount
        AndroidDownloadCountAscending,      // Sort by AndroidDownloadCount in ascending order
        AndroidDownloadCountDescending,     // Sort by AndroidDownloadCount in descending order

        // Sort by IosDownloadCount
        IosDownloadCountAscending,          // Sort by IosDownloadCount in ascending order
        IosDownloadCountDescending,         // Sort by IosDownloadCount in descending order

        // Sort by CreatedDateTime
        CreatedDateTimeAscending,           // Sort by CreatedDateTime in ascending order
        CreatedDateTimeDescending           // Sort by CreatedDateTime in descending order
    }
}
