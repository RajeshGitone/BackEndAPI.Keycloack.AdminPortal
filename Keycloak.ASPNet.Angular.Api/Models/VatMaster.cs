using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class VatMaster
    {
        [Key]
        public long VatID { get; set; }
        public String Country { get; set; }
        public int VatPercentage { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

    }
}
