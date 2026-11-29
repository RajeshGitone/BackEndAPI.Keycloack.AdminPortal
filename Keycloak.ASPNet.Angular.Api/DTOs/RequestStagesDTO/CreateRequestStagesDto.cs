using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class CreateRequestStagesDto
    {
        // Required properties for creating a RequestStages record
        public int? StatusID { get; set; }

        public string? RequesTypeKey { get; set; }

        public int PendingStageNo_Requestor { get; set; }
    }
}
