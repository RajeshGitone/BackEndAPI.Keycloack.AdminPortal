using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    [Table("Banks")]
    public class Banks
    {
        [Key]
        [Column("BankID")]
        public int BankID { get; set; }

        [Column("BankName")]
        [MaxLength(200)]
        public string BankName { get; set; }

        [Column("AR_BankName")]
        [MaxLength(200)]
        public string AR_BankName { get; set; }

        [Column("IsActive")]
        public int? IsActive { get; set; }  // Nullable int

        [Column("IBAN_Prefix")]
        [MaxLength(100)]
        public string IBAN_Prefix { get; set; }

        [Column("BankAPIOracleData")]
        public string BankAPIOracleData { get; set; }  // Using string for nvarchar(-1)

        [Column("BankAccountAPIOracleData")]
        public string BankAccountAPIOracleData { get; set; }  // Using string for nvarchar(-1)

        [Column("BankBranchAPIOracleData")]
        public string BankBranchAPIOracleData { get; set; }  // Using string for nvarchar(-1)

        [Column("SwiftCode")]
        [MaxLength(20)]
        public string SwiftCode { get; set; }
    }
}
