namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class UserTypeHistoriesDto
    {
        public int HistoryId { get; set; }
        public int? UserId { get; set; }
        public int? UserTypeId { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public int? CollectorId { get; set; }
        public string Name_Readonly { get; set; }
        public string CollectorName_Readonly { get; set; }
        public string ReqSubType_Readonly { get; set; }

    }
}
