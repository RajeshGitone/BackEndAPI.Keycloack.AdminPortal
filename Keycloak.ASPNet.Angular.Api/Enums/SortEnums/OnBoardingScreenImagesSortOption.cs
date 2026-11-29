namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum OnBoardingScreenImagesSortOption
    {
        IdAscending, IdDescending,
        OrderNoAscending,            // Sort by OrderNo in ascending order
        OrderNoDescending,           // Sort by OrderNo in descending order
        TitleAscending,              // Sort by Title in ascending order
        TitleDescending,             // Sort by Title in descending order
        ArTitleAscending,            // Sort by Ar_Title (Arabic Title) in ascending order
        ArTitleDescending,           // Sort by Ar_Title (Arabic Title) in descending order
        DescriptionAscending,        // Sort by Description in ascending order
        DescriptionDescending,       // Sort by Description in descending order
        ArDescriptionAscending,      // Sort by Ar_Description (Arabic Description) in ascending order
        ArDescriptionDescending,     // Sort by Ar_Description (Arabic Description) in descending order
        IsActiveAscending,           // Sort by IsActive in ascending order (false to true)
        IsActiveDescending,          // Sort by IsActive in descending order (true to false)
       
    }
}
