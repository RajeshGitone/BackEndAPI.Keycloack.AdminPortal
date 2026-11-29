using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Categories
    {
        [Key]
        [Column("CatID")]
        public int CatId { get; set; }

        public int? Catseq { get; set; }

        [StringLength(200)]
        public string? CatDesc { get; set; }


        [Column("AR_CatDesc")]
        [StringLength(200)]
        public string? ArCatDesc { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Commission { get; set; }

        [Column("Qoute_Time", TypeName = "decimal(18, 0)")]
        public decimal? QouteTime { get; set; }

        [Column("Customer_Comm", TypeName = "decimal(18, 0)")]
        public decimal? CustomerComm { get; set; }

        [Column("Coll_Comm", TypeName = "decimal(18, 0)")]
        public decimal? CollComm { get; set; }

        [Column("Buyer_Comm", TypeName = "decimal(18, 0)")]
        public decimal? BuyerComm { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Distance { get; set; }

        [Column("CityID")]
        public int? CityId { get; set; }

        public City? City { get; set; }

        public int? IsActive { get; set; }

        [Column("ZoneID")]
        public int? ZoneId { get; set; }
        public Zones? Zones { get; set; }

        public int? TxnType { get; set; }

        public int? LockInPeriod { get; set; }

        public int? ReqLeadTime { get; set; }

        public decimal? CollectorPenaltyAmt { get; set; }

        public decimal? BusinessExtraHrs { get; set; }

        public int? CollPenaltyTimeoutInDays { get; set; }
    }
}