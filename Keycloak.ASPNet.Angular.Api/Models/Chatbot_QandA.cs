using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Chatbot_QandA
    {
        [Key]
        [Column("QuestionId")]
        public int QuestionId { get; set; }

        public Chatbot_Options? Chatbot_Options { get; set; }

        [Column("OptionId")]
        public int? OptionId { get; set; }


        [Column("Question_Desc")]
        [StringLength(1000)]
        public string? Question_Desc { get; set; }

        [Column("Answer_Desc")]
        [StringLength(1000)]
        public string? Answer_Desc { get; set; }

        [Column("Ar_Question_Desc")]
        [StringLength(1000)]
        public string? Ar_Question_Desc { get; set; }

        [Column("Ar_Answer_Desc")]
        [StringLength(1000)]
        public string? Ar_Answer_Desc { get; set; }

        [Column("Hi_Question_Desc")]
        [StringLength(1000)]
        public string? Hi_Question_Desc { get; set; }

        [Column("Hi_Answer_Desc")]
        [StringLength(1000)]
        public string? Hi_Answer_Desc { get; set; }

        [Column("IncludeAgentContact")]
        public bool? IncludeAgentContact { get; set; }
    }
}