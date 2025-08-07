using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class EducationDetails
    {
        public string StreamTen { get; set; }
        public string Board10 { get; set; }
        public string PassingYear10 { get; set; }
        public string Subject10 { get; set; }
        public string MaxMarks10 { get; set; }
        public string Rno10 { get; set; }
        public string MarkObtains10 { get; set; }
        public string Percentage10 { get; set; }

        public string Stream12 { get; set; }
        public string Rno12 { get; set; }
        public string Rno14 { get; set; }
        public string Rno13 { get; set; }
        public string Board12 { get; set; }
        public string PassingYear12 { get; set; }
        public string Subject12 { get; set; }
        public string MaxMarks12 { get; set; }
        public string MarkObtains12 { get; set; }
        public string Percentage12 { get; set; }

        public string Stream13 { get; set; }
        public string Board13 { get; set; }
        public string PassingYear13 { get; set; }
        public string Subject13 { get; set; }
        public string MaxMarks13 { get; set; }
        public string MarkObtains13 { get; set; }
        public string Percentage13 { get; set; }

        public string Stream14 { get; set; }
        public string Board14 { get; set; }
        public string PassingYear14 { get; set; }
        public string Subject14 { get; set; }
        public string MaxMarks14 { get; set; }
        public string MarkObtains14 { get; set; }
        public string Percentage14 { get; set; }
        public int CheckUpTo { get; set; }
        public string MyCurrentSem { get; set; }
        public string StudentHName { get; set; }
        public string FatherHName { get; set; }
        public string MotherHName { get; set; }
        public string FatherContact { get; set; }
        public string MotherContact { get; set; }
        public string EmgContact { get; set; }
        public string UUIDNo { get; set; }
        public string Student_FName { get; set; }
        public string StuDOB { get; set; }
        public string Category { get; set; }
        public string Sub_Category { get; set; }
        public string Father_Name { get; set; }
        public string Father_Qualification { get; set; }
        public string Father_Occupation { get; set; }
        public string Mother_Email { get; set; }
        public string Mother_Name { get; set; }
        public string Mother_Occupation { get; set; }
        public string Mother_Qualification { get; set; }
        public string Lib_Code { get; set; }
        public string Per { get; set; }
        public string Corr { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string Corr_Mob_Student { get; set; }
        public string Father_Email { get; set; }
        public string High_School { get; set; }
        public string Inter_School { get; set; }
        public string Grad_School { get; set; }
        public string PG_School { get; set; }
    }

    public class TryParam
    {
        public string Text { get; set; }
        public string SubText { get; set; }
        public string Value { get; set; }
        public string Tagline { get; set; }
    }
}