using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HomeAttendance
    {
        public string LecDate { get; set; }
        public List<string> Lec { get; set; }
        public string FeedbackRate { get; set; }
        public string FeedbackComment { get; set; }
        public string LecID { get; set; }
        public string Topic { get; set; }
    }
}