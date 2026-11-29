using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class LookUp_Values
    {
        [Key]
        [Column("ValueID")]
        public int ValueId { get; set; }

        public LookUp_Header? LookUp_Header { get; set; }

        [Column("LookID")]
        public int? LookId { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }

        [Column("AR_Description")]
        [StringLength(200)]
        public string? ArDescription { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        public string? Agreement { get; set; }

        [Column("AR_Agreement")]
        public string? ArAgreement { get; set; }

        [StringLength(50)]
        public string? ReqType { get; set; }

        [StringLength(50)]
        public string? UserType { get; set; }

        public int? IsContract { get; set; }

        public int? LegalCnt { get; set; }

        [StringLength(150)]
        public string? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedDateTime { get; set; }

        [StringLength(50)]
        public string? UpdatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedDateTime { get; set; }
    }
}