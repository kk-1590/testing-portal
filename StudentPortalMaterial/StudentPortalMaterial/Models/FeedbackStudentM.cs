using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class FeedbackStudentM
    {
        public int SNo { set; get; }
        public string Question { get; set; }
        public string AnswerType { get; set; }
        public string MyList { get; set; }
        public string GroupName { get; set; }
        public int MaxPoint { get; set; }
        public int id { get; set; }
        public string Answer { get; set; }
        public string FeedbaclId { get; set; }
        public string FeedbackName { get; set; }
        public string BatchId { get; set; }
        public string SubCode { get; set; }

        public string SemType { get; set; }
        public string Reason { get; set; }
        
    }
}