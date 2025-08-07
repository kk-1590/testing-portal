using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class DualAdmitSummery
    {
        public DualAdmitSummery()
        {
            
        }
        public DualAdmitSummery(string name, string fatherName, string glaRegNo, string glaRegNoDual, string course, string courseDual, string remark, string rejectedReason, string finalStatus, string applyOn,string referenceNo, List<DualAdmiAuthority> authority)
        {
            Name = name;
            FatherName = fatherName;
            GlaRegNo = glaRegNo;
            GlaRegNoDual = glaRegNoDual;
            Course = course;
            CourseDual = courseDual;
            Remark = remark;
            RejectedReason = rejectedReason;
            FinalStatus = finalStatus;
            ApplyOn = applyOn;
            Authority = authority;
            ReferenceNo = referenceNo;
        }

        public string Name { get; set; }
        public string FatherName { get; set; }
        public string GlaRegNo { get; set; }
        public string GlaRegNoDual { get; set; }
        public string Course { get; set; }
        public string CourseDual { get; set; }
        public string Remark { get; set; }
        public string RejectedReason { get; set; }
        public string FinalStatus { get; set; }
        public string ApplyOn { get; set; }
        public string ReferenceNo { get; set; }

        public List<DualAdmiAuthority> Authority { get; set; }

    }
    public class DualAdmiAuthority
    {
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string Status { get; set; }
        public string AppDate { get; set; }
    }
    public class PHdPayble
    {
        public string LWP { get; set; }
        public string MonthDays    { get; set; }
        public string WorkingDays  { get; set; }
        public string TotalStipend     { get; set; }
        public string PayableStipend  { get; set; }
        public string AnyDeduction   { get; set; }
        public string NetStipend { get; set; }
        public string AnyError { get; set; }
    }

    public class AdvisorComm
    {
        public string Sem { get; set; }
        public string Sec { get; set; }
        public String Message { get; set; }
        public string CommWith { get; set; }
        public string CommType { get; set; }
        public string CommBy { get; set; }
        public string SendOn { get; set; }
        public string SendByName { get; set; }
        public string SendByRole { get; set; }
        public string SendByCode { get; set; }
        public string MsgFlag { get; set; }
    }

    public class personalNew{
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public string dob { get; set; }
        public string mobs { get; set; }
        public string gender { get; set; }
        public string email { get; set; }
        public string category { get; set; }
        public string subCat { get; set; }
        public string blood { get; set; }
        public string religion { get; set; }
        public string adhar { get; set; }
        public string fname { get; set; }
        public string foccupation { get; set; }
        public string fqualification { get; set; }
        public string fmob { get; set; }
        public string femail { get; set; }
        public string mname { get; set; }
        public string moccupation { get; set; }
        public string mqualification { get; set; }
        public string mmob { get; set; }
        public string memail { get; set; }
        public string income { get; set; }
        public string pan { get; set; }
        public string mdept { get; set; }
        public string mdesg { get; set; }
        public string fdept { get; set; }
        public string fdesg { get; set; }
        public string ABCID { get; set; }

    }
    public class BranchCH
    {
        public string MinQuaText2 { get; set; }
        public string Type { get; set; }
        public string Course { get; set; }
        public string Branch { get; set; }
        public string AddType { get; set; }
        public string MinQua { get; set; }
        public string Category { get; set; }
        public string Discipline { get; set; }
        public string DisciplineText { get; set; }
        public string MinQuaText { get; set; }
        public string Semester { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }

        public string BoardUniversity { get; set; }
        public string PassingYear { get; set; }
        public string Percentage { get; set; }
        public string PCMPercentage { get; set; }

        public string ReferredBy { get; set; }
        public string ReferredByCode { get; set; }
        public string RefferalCode { get; set; }
    }

    public class residentialNew {
        public string empemgContact { get; set; }
        public string emgRel { get; set; }
        public string emgCity { get; set; }
        public string emgName { get; set; }

        public string perPin { get; set; }
        public string perDistrict { get; set; }
        public string perState { get; set; }
        public string perCountry { get; set; }
        public string perTehsil { get; set; }
        public string perAddres { get; set; }

        public string corPin { get; set; }
        public string corDistrict { get; set; }
        public string corState { get; set; }
        public string corCountry { get; set; }
        public string corTehsil { get; set; }
        public string corAddres { get; set; }
        public string corResidentialArea { get; set; }
    }
    public class Country {
        public string Countr { get; set; }
        public string State { get; set; }
        public string District { get; set; }
    }
}