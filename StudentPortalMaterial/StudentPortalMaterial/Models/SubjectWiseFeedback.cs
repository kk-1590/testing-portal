using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class SubjectWiseFeedback
    {
        public string Session1 { get; set; }
        public string BatchId { get; set; }
        public string SubCode { get; set; }
        public string SubName { get; set; }
        public string EmpName { get; set; }
        public string EmpId { get; set; }
        public string Category { get; set; }
        public string Done { get; set; }
        public string Doneon { get; set; }
    }
}