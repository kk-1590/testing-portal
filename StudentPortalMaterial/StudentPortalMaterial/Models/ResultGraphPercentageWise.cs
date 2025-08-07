using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class ResultGraphPercentageWise
    {
        public string[] semester{ get; set; }
        public double[] percentage { get; set; }
        public decimal OverAllP{ get; set; }
    }
}