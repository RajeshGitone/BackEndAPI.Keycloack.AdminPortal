using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class RequestTypeCityDto
    {
        //public int ReqTypeId { get; set; }
        //public string? RequestType { get; set; } 
        //public string? Ar_RequestType { get; set; }
        //public string? RequestTypeKey { get; set; }
        //public int? IsActive { get; set; } // Consider using bool if only active/inactive status
        //public DateTime? ModifiedDate { get; set; }
        //public string? CityName { get; set; }

        public int Id { get; set; }
        public int CityId { get; set; }
        public String? CityName { get; set; }
        public int? ZoneId { get; set; }
        public String? ZoneName { get; set; }
        public string? RequestType { get; set; }
        public string? RequestTypeKey { get; set; }
        public string? Ar_RequestType { get; set; }
        public int? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        
    }
}