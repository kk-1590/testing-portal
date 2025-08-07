using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class GraphResultSpiCpi
    {
        public string[] Sem { get; set; }
        public double[] SPI { get; set; }
        public double[] CPI { get; set; }
        public double OverAllP { get; set; }
    }
}