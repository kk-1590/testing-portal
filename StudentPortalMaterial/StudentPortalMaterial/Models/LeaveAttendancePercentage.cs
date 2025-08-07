using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class LeaveAttendancePercentage
    {
        public string SuCode { get; set; }
        public string Percentage { get; set; }
        public string SuName { get; set; }
        public string SuType { get; set; }
        public string LecDateFE { get; set; }
        public string BGColor { get; set; }
        public string OverPer { get; set; }
        public string OverColor { get; set; }
    }
}