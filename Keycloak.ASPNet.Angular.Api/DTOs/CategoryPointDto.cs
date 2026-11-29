using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class CategoryPointDto
    {
        public int PointId { get; set; }

        public string? Category { get; set; }

        public string? ArCategory { get; set; }

        public string? MaterialType { get; set; }

        public string? Uom { get; set; }

        public string? ArUom { get; set; }

        public decimal? PointsAssign { get; set; }

        public decimal? Price { get; set; }

        public string? UserType { get; set; }

        public string? CatName { get; set; }

        public string? ArCatName { get; set; }

        public decimal? Commission { get; set; }

        public decimal? Coll_Comm { get; set; }

        public decimal? Buyer_Comm { get; set; }

        public decimal? Qty { get; set; }

        public decimal? MinQty { get; set; }
        public int? CatId { get; set; }
        public string? CategoryName { get; set; }
        public int? ZoneId { get; set; }
        public string? ZoneName { get; set; }
        public int? CityId { get; set; }
        public string? CityName { get; set; }

        public int? IsActive { get; set; }

        public decimal? Penalty { get; set; }

        public decimal? Vat { get; set; }

        public decimal? VatAmount { get; set; }

        public string? RequestType { get; set; }
    }
}