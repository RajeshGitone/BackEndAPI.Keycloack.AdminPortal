using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum LookUpHeaderSortOption
    {
        LookIdAscending,          // Sort by LookId in ascending order
        LookIdDescending,         // Sort by LookId in descending order
        DescriptionAscending,     // Sort by Description in ascending order
        DescriptionDescending,    // Sort by Description in descending order
        MajorCatAscending,        // Sort by MajorCat in ascending order
        MajorCatDescending,       // Sort by MajorCat in descending order
        ArDescriptionAscending,   // Sort by AR_Description in ascending order
        ArDescriptionDescending,  // Sort by AR_Description in descending order
        ArMajorCatAscending,      // Sort by AR_MajorCat in ascending order
        ArMajorCatDescending      // Sort by AR_MajorCat in descending order
    }
}