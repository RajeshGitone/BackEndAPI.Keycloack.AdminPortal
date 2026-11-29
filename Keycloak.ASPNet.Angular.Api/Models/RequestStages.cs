using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class RequestStages
    {
        [Key]
        public int Id { get; set; }

        public long? StatusID { get; set; }

        public StatusInfo? StatusInfo { get; set; }

   

        public string? RequesTypeKey { get; set; }

        [Required]
        public int PendingStageNo_Requestor { get; set; }
    }

}
