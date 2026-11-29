using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class BusinessHourLogs
    {
        [Key]
        public long Id { get; set; } // bigint (Auto-generated unique identifier)
        public int UserID { get; set; } // int (Foreign key or user identifier)

        // DayOfWeek, Action, StartTime, EndTime are strings (nvarchar in SQL)
        public string? DayOfWeek { get; set; }
        public string? Action { get; set; }

        // StartTime and EndTime are strings in SQL, but could be DateTime in C# if they represent time
        public string? StartTime_OldVal { get; set; }
        public string? StartTime_NewVal { get; set; }
        public string? EndTime_OldVal { get; set; }
        public string? EndTime_NewVal { get; set; }

        // IsWorkingDay values are bit (1 or 0) in SQL, but represented as bool in C#
        public bool? IsWorkingDay_OldVal { get; set; }
        public bool? IsWorkingDay_NewVal { get; set; }

        // CreatedDateTime is a datetime in SQL and DateTime in C#
        public DateTime? CreatedDateTime { get; set; }

        // Read-only fields represented as strings
        public string? ReqSubType_Readonly { get; set; }
        public string? Name_Readonly { get; set; }
    }
}
