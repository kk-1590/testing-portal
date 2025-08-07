using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class CpiCalInstruction
    {
        public string RuleSubject { get; set; }
        public string Title { get; set; }
        public string LMarks { get; set; }
        public string UMarks { get; set; }
        public string Grade { get; set; }
        public string GradePoint { get; set; }
        public string GradeDesc { get; set; }
    }
}