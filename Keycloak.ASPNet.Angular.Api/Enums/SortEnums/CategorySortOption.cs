namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum CategorySortOption
    {
        CatIDAscending,
        CatIDescending,             
        DescriptionAscending,  // Sort by CategoryName in ascending order
        DescriptionDescending, // Sort by CategoryName in descending order
        IsActiveAscending,     // Sort by IsActive status (false first, then true)
        IsActiveDescending     // Sort by IsActive status (true first, then false)
        
    }
}