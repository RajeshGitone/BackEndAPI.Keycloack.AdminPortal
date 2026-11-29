namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum CategoryPointsSortOption
    {
        // Sort by PointId (Ascending or Descending)
        PointIdAscending,
        PointIdDescending,

        // Sort by Category (Ascending or Descending)
        CategoryAscending,
        CategoryDescending,

        // Sort by IsActive status (Ascending or Descending)
        IsActiveAscending,     // Sort by IsActive status (false first, then true)
        IsActiveDescending     // Sort by IsActive status (true first, then false)
    }
}
