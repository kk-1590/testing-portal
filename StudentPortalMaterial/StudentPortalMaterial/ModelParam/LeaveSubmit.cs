using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using StudentPortalMaterial.Models;

namespace StudentPortalMaterial.ModelParam
{
    public class LeaveSubmit
    {
        public string LeaveCat { get; set; }
        public string LeaveType { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string Remark { get; set; }
        public string DocExt { get; set; }
        public string ErrorMessage { get; set; }
        public string EventDetails { get; set; }
        public List<LeaveAttendanceDetails> ADetailsStr { get; set; }
        public List<LeaveAttendancePercentage> APerStr { get; set; }
    }
}