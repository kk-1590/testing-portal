using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class PlacementRound
    {
        public int RoundNo { get; set; }
        public string RoundName { get; set; }
    }

    public class EarlyEntry {
        public string CmpId { get; set; }
        public string CompanyAddress { get; set; }
        public string HrEmail { get; set; }
        public string HrContact { get; set; }
        public string HrName { get; set; }
        public string CompanyCountry { get; set; }
        public string CompanyState { get; set; }
        public string CompanyDistrict { get; set; }
        public string PlacementSource { get; set; }
        public string DtPlacedCompany { get; set; }
        public string JoinDt { get; set; }
        public string TypeOfPlacement { get; set; }
        public string Ctc { get; set; }
        public string Comment { get; set; }
        public string RefNo { get; set; }
        public string Date { get; set; }
        public string RelatedId { get; set; }
        public string RelatedName { get; set; }
    }
}