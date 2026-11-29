namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum LegalAgreementsSortOption
    {
        // Sort by Description in ascending order
        DescriptionAsc,

        // Sort by Description in descending order
        DescriptionDesc,

        // Sort by Created Date in ascending order
        CreatedDateAsc,

        // Sort by Created Date in descending order
        CreatedDateDesc,

        // Sort by Agreement Category in ascending order
        CategoryAsc,

        // Sort by Agreement Category in descending order
        CategoryDesc,

        // Sort by IsContract (ascending order)
        IsContractAsc,

        // Sort by IsContract (descending order)
        IsContractDesc

        // You can add more options based on other fields of the LegalAgreement model.
    }
}
