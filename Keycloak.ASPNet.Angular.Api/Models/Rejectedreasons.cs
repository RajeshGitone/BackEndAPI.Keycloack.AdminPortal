using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Rejectedreasons
    {
        [Key]
        [Column(TypeName = "numeric(18, 0)")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal LineID { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(50)]
        public string? ReqCategory { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }


        [StringLength(200)]
        public string? AR_Description { get; set; }

        [StringLength(50)]
        public string? CatDesc { get; set; }


        public int? ValueID { get; set; }

        [StringLength(100)]
        public string? UserType { get; set; }


        [StringLength(100)]
        public string? ApplicableFor { get; set; }
    }
}
