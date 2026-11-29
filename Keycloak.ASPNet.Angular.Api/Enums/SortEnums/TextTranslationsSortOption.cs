using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum TextTranslationsSortOption
    {
        TextIdAscending,            // Sort by TextId in ascending order
        TextIdDescending,           // Sort by TextId in Descending order
        TitleAscending,             // Sort by Title in ascending order
        TitleDescending,            // Sort by Title in descending order
        TextTypeAscending,          // Sort by TextType in ascending order
        TextTypeDescending,         // Sort by TextType in descending order
    }
}
