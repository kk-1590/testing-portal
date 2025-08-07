using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class PrepDetails
    {
        public string SubName { get; set; }
        public string Session { get; set; }
        public string ExamType { get; set; }
        public string Semester { get; set; }
        public string Status { get; set; }
        public string ExamDate { get; set; }
        public string ExamTime { get; set; }
        public string Total { get; set; }
        public string Correct { get; set; }
        public string  InCorrect { get; set; }
        public string Skip { get; set; }
        public string Score { get; set; }
        public string Duration { get; set; }
        public string NegMarks { get; set; }
        public string TimeTaken { get; set; }
        public string Flag { get; set; }
    }
    public class ProjectTaken {
        public string Source { get; set; }
        public string Type { get; set; }
        public string Group { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string Guide { get; set; }
        public string GuideCode { get; set; }
        public string Submited { get; set; }
        public string Sem { get; set; }
        public string ProjectArea { get; set; }
        public string Attach { get; set; }
        public string ProjectDuration { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonNumber { get; set; }
        public string AgencyName { get; set; }
    }
}