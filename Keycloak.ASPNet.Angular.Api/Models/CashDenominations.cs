using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class CashDenominations
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SARDenomination { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}