namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class BusinessHoursListDto
    {
        public int? UserId { get; set; }  // Nullable int for UserId
        public string? FullName { get; set; }  // nvarchar(200) for FullName
        public string? CityName { get; set; }  // nvarchar(100) for CityName
        public string? DayOfWeek { get; set; }  // nvarchar(-1) for DayOfWeek (can hold any length string)
        public string? StartTime { get; set; }  // nvarchar(50) for StartTime
        public string? EndTime { get; set; }  // nvarchar(50) for EndTime
        public bool? IsWorkingDay { get; set; }  // Nullable bit for IsWorkingDay
    }
}
