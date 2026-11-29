namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class UserTypeHistories
    {
        public int HistoryId { get; set; }
        public int? UserId { get; set; }
        public int? UserTypeId { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public int? CollectorId { get; set; }
        public string Name_Readonly { get; set; }
        public string CollectorName_Readonly { get; set; }
        public string ReqSubType_Readonly { get; set; }


        //public int HistoryId { get; set; }          // [HistoryId] [int] IDENTITY(1,1) NOT NULL
        //public int UserId { get; set; }             // [UserId] [int] NOT NULL
        //public Users? Requestor { get; set; }
        //public int UserTypeId { get; set; }         // [UserTypeId] [int] NOT NULL
        //public SmartSort_Roles? SmartSort_Roles { get; set; }
        //public DateTime UpdatedDateTime { get; set; } //  NOT NULL
        //public int? CollectorId { get; set; }
        //public Users? Collector { get; set; }
    }
}
