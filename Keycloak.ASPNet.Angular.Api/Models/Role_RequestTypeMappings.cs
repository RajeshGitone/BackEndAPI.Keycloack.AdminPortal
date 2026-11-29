using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Role_RequestTypeMappings
    {
        [Key]
        public int Id { get; set; }

        public SmartSort_Roles? SmartSort_Roles { get; set; }
        //public City? City { get; set; }

        //[ForeignKey("SmartSort_Roles")]
        public int SmartSortRoleId { get; set; }

        public RequestTypeCity? RequestTypeCity { get; set; }
        
        //public int CityId { get; set; }  // Ensure this column exists in the database if you're accessing it directly

        //[ForeignKey("RequestType_City")]
        public int RequestTypeCityId { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public DateTime? ModifiedDateTime { get; set; }
    }
}