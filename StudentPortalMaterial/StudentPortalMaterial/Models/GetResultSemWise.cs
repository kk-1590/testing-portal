using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class GetResultSemWise
    {
        public string SuCode { get; set; }
        public string SuName { get; set; }
        public double GP { get; set; }
        public int  Credit{ get; set; }
        public string Grade { get; set; }
        public string CC { get; set; }
        public string CGP { get; set; }
        public string CPI { get; set; }
        public string STCtxt { get; set; }
        public string SGPtxt { get; set; }
        public string SPItxt { get; set; }
        public string ResultType { get; set; }
        public string STC { get; set; }
        public string SGP { get; set; }
        public string SPI { get; set; }
        public string OGPA { get; set; }
        public int GpPrintInResult { get; set; } = 1;
    }
}