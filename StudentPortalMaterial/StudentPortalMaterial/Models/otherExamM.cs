using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class RegClass
    {
        public string yr { get; set; }
        public string refno { get; set; }
        public string srollNo { get; set; }
        public string ContactPerId { get; set; }
        public string ContactPerDept { get; set; }
        public string ContactPerName { get; set; }
        public string ContactPerDesig { get; set; }
        public string course_cc { get; set; }
        public string Branch { get; set; }
        public string sname { get; set; }
        public string stid { get; set; }
        public string course { get; set; }
        public string Tag { get; set; }
        public string clubName { get; set; }
        public string clubId { get; set; }
        public string Session { get; set; }
        public string RegFee { get; set; }
        public string ContactPer { get; set; }
        public string Club_Timing_Start { get; set; }
        public string Club_Timing_Close { get; set; }
        public string RegFrom { get; set; }
        public string Req_On { get; set; }
        public string RegTill { get; set; }
        public string Feerule { get; set; }
    }
    public class otherExamM
    {
        public string ExamType { get; set; }
        public string ExamName { get; set; }
        public string ExamDate { get; set; }
        public string description { get; set; }
        public string ResultSt { get; set; }
        public string Percentage { get; set; }
        public string Rank { get; set; }
        public string ResultDeclaredDate { get; set; }
        public string Id { get; set; }
        public string StudentId { get; set; }
        public string AppSt { get; set; }
        public string Remark { get; set; }
        public string EID { get; set; }
    }
}