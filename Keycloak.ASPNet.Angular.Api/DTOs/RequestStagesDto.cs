using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class RequestStagesDto
    {
        public int Id { get; set; }
        [Column("StatusID")]
        public int? StatusID { get; set; }
        public string? ChStatus { get; set; }

        public string? RequesTypeKey { get; set; }

        public int PendingStageNo_Requestor { get; set; }

       
    }
}