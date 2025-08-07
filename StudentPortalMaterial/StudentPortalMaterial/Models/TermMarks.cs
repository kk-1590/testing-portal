using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class TermMarks
    {
        public string SuCode { get; set; }
        
        public string M1 { get; set; }
        public string M2 { get; set; }
        public string M3 { get; set; }

        public string M1Max { get; set; }
        public string M2Max { get; set; }
        public string M3Max { get; set; }        
    }
}