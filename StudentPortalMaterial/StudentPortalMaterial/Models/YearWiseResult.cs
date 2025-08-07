using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class YearWiseResult
    {
        public string SuCode { get; set; }
        public string SuName { get; set; }
        public string Max { get; set; }
        public string Min { get; set; }
        public string Int { get; set; }
        public string Ext { get; set; }
        public string Obt { get; set; }
        public string Remark { get; set; }
        public string ResultType { get; set; }
        public int[] MaxA { get; set; }
        public int[] ObtA{ get; set; }
        //public string SecondM { get; set; }
        //public string SecondO { get; set; }
        //public string ThirdM { get; set; }
        //public string ThirdO { get; set; }
        //public string FourthM { get; set; }
        //public string FourthO { get; set; }
    }
}