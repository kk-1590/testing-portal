using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HelpD {
        public string Qid { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string On { get; set; }
    }
    public class Assignment
    {
        public string TransactionId { get; set; }
        public string AssignmentId { get; set; }
        public string Type { get; set; }
        public string SubmitedType { get; set; }
        public string Mode { get; set; }
        public string Title { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
        public string Till { get; set; }
        public string Status { get; set; }
        public string Obt { get; set; }
        public string IsNew { get; set; }
        public string Feedback { get; set; }
        public string AttLink { get; set; }
        public string GivenLink { get; set; }
        public string EID { get; set; }
    }
}