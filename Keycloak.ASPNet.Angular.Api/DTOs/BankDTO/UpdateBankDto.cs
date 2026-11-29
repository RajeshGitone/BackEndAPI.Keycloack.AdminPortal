namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class UpdateBankDto
    {
        public int BankID { get; set; } // Unique identifier for the bank

        public string BankName { get; set; } // Name of the bank in English

        public string AR_BankName { get; set; } // Name of the bank in Arabic

        public int? IsActive { get; set; } // Bank's active status (nullable)

        public string? IBAN_Prefix { get; set; } // Prefix for the IBAN

        public string? BankAPIOracleData { get; set; } // Data related to the Bank API (Oracle)

        public string? BankAccountAPIOracleData { get; set; } // Data related to Bank Account API (Oracle)

        public string? BankBranchAPIOracleData { get; set; } // Data related to Bank Branch API (Oracle)

        public string? SwiftCode { get; set; } // SWIFT/BIC code for the bank
    }
}
