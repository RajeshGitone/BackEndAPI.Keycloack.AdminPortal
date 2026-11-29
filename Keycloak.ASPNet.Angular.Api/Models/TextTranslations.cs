using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;


namespace Keycloak.ASPNet.Angular.Api.Models

{
    [Table("TxtTranslations")]

    public class TextTranslations
    {
        [Key]
        public int TextId { get; set; }

        [StringLength(50)]
        public string? Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string EnglishText { get; set; }

        [Required]
        [StringLength(1000)]
        public string ArabicText { get; set; }

        [Required]
        [StringLength(50)]
        public string KeyWord { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? LastUpdatedDateTime { get; set; }

        [StringLength(100)]
        public string? LastUpdatedBy { get; set; }

        [Required]
        [StringLength(50)]
        public string TextType { get; set; }

        [Required]
        [StringLength(100)]
        public string Remarks { get; set; }
    }
}