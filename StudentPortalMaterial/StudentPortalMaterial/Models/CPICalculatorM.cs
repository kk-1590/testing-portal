using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class CPICalculatorM
    {
        public string SubName { get; set; }
        public string SubCode { get; set; }
        public int Creadit { get; set; }
        public int GP { get; set; }
        public string GradeName { get; set; }
        public List<DropdownTextValue> DropDown { get; set; }
    }
}