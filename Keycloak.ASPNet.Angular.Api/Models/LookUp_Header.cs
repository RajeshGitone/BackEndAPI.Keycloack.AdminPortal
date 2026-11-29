using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class LookUp_Header
    {
        [Key]
        [Column("lookID")]
        public int LookId { get; set; }

        public int? LookupType { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? MajorCat { get; set; }

        [Column("AR_Description")]
        [StringLength(100)]
        public string? ArDescription { get; set; }

        [Column("AR_MajorCat")]
        [StringLength(100)]
        public string? ArMajorCat { get; set; }
    }
}