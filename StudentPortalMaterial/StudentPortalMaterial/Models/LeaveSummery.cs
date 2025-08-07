using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class LeaveSummery
    {
        public string Session { get; set; }
        public string Semester { get; set; }
        public string LeaveType { get; set; }
        public string Days { get; set; }
    }
}