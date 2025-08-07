using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class StuDetails
    {
        public string Rollno { get; set; }
        public string EName { get; set; }
        public string EFName { get; set; }
        public string EMName { get; set; }
        public string HName { get; set; }
        public string HFName { get; set; }
        public string HMName { get; set; }
        public string Uid { get; set; }
        public string UpdateEngStu { get; set; }
        public string UpdateHindiStu { get; set; }
        public string UpdateEngFather { get; set; }
        public string UpdateHindiFather { get; set; }
        public string UpdateEngMother { get; set; }
        public string UpdateHindiMother { get; set; }
        public string UpdateUid { get; set; }
        public string Status { get; set; }
        public int AlreadyUpdate { get; set; }
        public string ImageUrl { get; set; }
    }
    public class Stude
    {
        public string mobileNo { get; set; }
        public string RollNo { get; set; }
        public string Email { get; set; }
    }

    public class UpdateStudentInfo
    {
        public string RollNo { get; set; }
        public string StuEngName { get; set; }
        public string StuHindiName { get; set; }
        public string MotherEngName { get; set; }
        public string MotherHindiName { get; set; }
        public string FatherEngName { get; set; }
        public string FatherHindiName { get; set; }
        public string Uid { get; set; }
        public string UpdateStuEngName { get; set; }
        public string UpdateStuHindName { get; set; }
        public string UpdateMotherEngName { get; set; }
        public string UpdateMotherHindiName { get; set; }
        public string UpdateFatherEngName { get; set; }
        public string UpdateFatherHindiName { get; set; }
        public string UpdateUid { get; set; }
        public string SubmittedBy { get; set; }
        public string SubmittedFrom { get; set; }
        public DateTime SubmittedOn { get; set; }
        public string ApprovalAuthority { get; set; }

    }


    public class SyllabusM
    {
        public string SubCode { get; set; }
        public string SubName { get; set; }
        public string SubTitle { get; set; }
        public string Url { get; set; }
        public string Credit { get; set; }
    }
    public class ExternalVisitM {
        public string Type { get; set; }
        public string City { get; set; }
        public string EventDate { get; set; }
        public string Address { get; set; }
        public string ExternalPersonName { get; set; }
        public string ExternalPersonContact { get; set; }
        public string AcademicLeaveReq { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string RecomendedBy { get; set; }
        public string ApprovedBy { get; set; }
        public string RecomendedStatus { get; set; }
        public string RecomendedOn { get; set; }
        public string ApprovedStatus { get; set; }
        public string ApprovedOn { get; set; }
        public string ApplyOn { get; set; }
        public string Att { get; set; }
    }
    public class PlacedCompanyInfo
    {
        public string RefNo { get; set; }
        public string CId { get; set; }
        public string cName { get; set; }
        public string Date { get; set; }
        public string Sal { get; set; }
        public string Type { get; set; }
        public string Officer { get; set; }
        public bool IsSel { get; set; }
    }
}