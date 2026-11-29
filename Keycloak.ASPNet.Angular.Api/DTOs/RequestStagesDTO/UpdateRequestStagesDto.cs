using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.RequestStagesDTO
{
    public class UpdateRequestStagesDto
    {

        // Required property to identify the record being updated
        //[Required]
        //public int Id { get; set; }

        // Fields that can be updated
        public int? StatusId { get; set; }

        public string? RequesTypeKey { get; set; }

        [Required]
        public int PendingStageNo_Requestor { get; set; }
    }
}
