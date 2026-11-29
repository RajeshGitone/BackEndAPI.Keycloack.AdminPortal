namespace Keycloak.ASPNet.Angular.Api.Enums.SortEnums
{
    public enum BanksSortOption
    {
        BankIDAscending,          // Sort by BankID in ascending order
        BankIDDescending,         // Sort by BankID in descending order
        BankNameAscending,        // Sort by BankName in ascending order
        BankNameDescending,       // Sort by BankName in descending order
        IsActiveAscending,        // Sort by IsActive status (false first, then true)
        IsActiveDescending,       // Sort by IsActive status (true first, then false)
        IBANPrefixAscending,      // Sort by IBAN_Prefix in ascending order
        IBANPrefixDescending,     // Sort by IBAN_Prefix in descending order
        SwiftCodeAscending,       // Sort by SwiftCode in ascending order
        SwiftCodeDescending       // Sort by SwiftCode in descending order
    }
}
