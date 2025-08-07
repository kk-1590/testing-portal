using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class LeaveDetails
    {
        public string Id { get; set; }
        public string LeaveCat { get; set; }
        public string LeaveType { get; set; }
        public string RequestDate { get; set; }
        public string LeaveDays { get; set; }
        public string Remark { get; set; }
        public string Reason { get; set; }
        public string RequestBy { get; set; }
        public string RecBy { get; set; }
        public string RecOn { get; set; }
        public string RecStatus { get; set; }
        public string AppBy { get; set; }
        public string AppOn { get; set; }
        public string AppStatus { get; set; }
        public string PassBy{ get; set; }
        public string PassOn { get; set; }
        public string PassStatus { get; set; }
        public string Status { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string PassCode { get; set; }
        public string AppCode { get; set; }
        public string Refno { get; set; }
        public string RecDes { get; set; }
        public string PassDeg { get; set; }
        public string AppDes { get; set; }
        public string RecSrc { get; set; }
        public string PassSrc { get; set; }
        public string AppSrc { get; set; }
        public string PdfUrl { get; set; }
    }
}