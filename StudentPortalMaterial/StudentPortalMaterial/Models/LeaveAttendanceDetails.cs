using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class LeaveAttendanceDetails
    {
        public bool check { get; set; }
        public int enable { get; set; }
        public string LecDate { get; set; }
        public string LecDateFE { get; set; }
        public string Details { get; set; }
        public string LecNo { get; set; }
        public string BGColor { get; set; }
        public string SuCode { get; set; }
        public string BatchId { get; set; }
        public string LecType { get; set; }
        public string Status { get; set; }
        public string LeaveCat { get; set; }
        public int Id { get; set; }
    }
}