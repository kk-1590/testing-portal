using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class StudentProfile
    {
        public List<ExperienceDetails> ExperienceDetails { get; set; } = new List<ExperienceDetails>();

        public List<EducationDetailsProfile> EducationDetails { get; set; } = new List<EducationDetailsProfile>();

        public List<SkillsDetails> SkillsDetails { get; set; } = new List<SkillsDetails>();

        public List<LeadershipDetails> LeadershipDetails { get; set; } = new List<LeadershipDetails>();

        public List<AchievementDetails> AchievementDetails { get; set; } = new List<AchievementDetails>();

        public List<StrengthWeakness> StrengthWeakness { get; set; } = new List<StrengthWeakness>();

        public List<AwardsAndRecognition> AwardsAndRecognition { get; set; } = new List<AwardsAndRecognition>();

        public List<Membership> Memberships { get; set; } = new List<Membership>();

        public List<SkillsDetails> Skills { get; set; } = new List<SkillsDetails>();

        public List<ResearchDetails> ResearchDetails { get; set; } = new List<ResearchDetails>();

        public List<Projects> Projects { get; set; } = new List<Projects>();

        public List<ConsultancyDetails> ConsultancyDetails { get; set; } = new List<ConsultancyDetails>();

        public List<Patents> Patents { get; set; } = new List<Patents>();

        public List<OnlineProfiles> OnlineProfiles { get; set; } = new List<OnlineProfiles>();

        public List<ExternalCertification> ExternalCertifications { get; set; } = new List<ExternalCertification>();

        public List<EducationDetails> EducationPrint { get; set; } = new List<EducationDetails>();

        public List<StudentBasicDetailsProfile> StudentBasicDetails { get; set; } = new List<StudentBasicDetailsProfile>();

        public List<string> KeySkills { get; set; } = new List<string>();
    }

    public class StudentBasicDetailsProfile
    {
        public string Course { get; set; }
        public string RollNo { get; set; }
        public string Name { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string DOB { get; set; }
        public string SMobile { get; set; }
        public string FMobile { get; set; }
        public string MMobile { get; set; }
        public string Gender { get; set; }
        public string Adhar { get; set; }
        public string SOemail { get; set; }
        public string SPemail { get; set; }
        public string Category { get; set; }
        public string Other { get; set; }
        public string FOccupation { get; set; }
        public string FEmail { get; set; }
        public string FQualifation { get; set; }
        public string MOccupation { get; set; }
        public string MEmail { get; set; }
        public string MQualifation { get; set; }
        public string CommBy { get; set; }
        public string PAddressL1 { get; set; }
        public string PAddressL2 { get; set; }
        public string PTehsil { get; set; }
        public string PCountry { get; set; }
        public string PState { get; set; }
        public string PDistrict { get; set; }
        public string PPin { get; set; }
        public string PTelephone { get; set; }
        public string CAddressL1 { get; set; }
        public string CAddressL2 { get; set; }
        public string CTehsil { get; set; }
        public string CCountry { get; set; }
        public string CState { get; set; }
        public string CDistrict { get; set; }
        public string CPin { get; set; }
        public string CTelephone { get; set; }
        public string FileNo { get; set; }

        public string EName { get; set; }
        public string ERelation { get; set; }
        public string ECity { get; set; }
        public string EContact { get; set; }
        public string FortigateId { get; set; }
        public string FortigatePass { get; set; }
        public string EmailPass { get; set; }
        public string Email { get; set; }

        public string E_Student_Id { get; set; }

        public StudentBasicDetailsProfile()
        {

        }
    }

    public class PersonalDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string IdentifiactionId { get; set; } = "";
        public string IdentifiactionNo { get; set; } = "";
        public string Gender { get; set; } = "";
        public string DOB { get; set; } = "";
        public string FatherName { get; set; } = "";
        public string MotherName { get; set; } = "";
        public string Country { get; set; } = "";
        public string State { get; set; } = "";
        public string District { get; set; } = "";
        public string Religion { get; set; } = "";
        public string MaritalStatus { get; set; } = "";
        public string Category { get; set; } = "";
        public string CorrAddress { get; set; } = "";
        public string PermanentAddress { get; set; } = "";
        public string LastUpdatedBy { get; set; } = "";
        public string LastUpdatedOn { get; set; } = "";
        public string LastUpdatedFrom { get; set; } = "";

        public string OldId { get; set; } = "";
        public string OldUserId { get; set; } = "";
        public string OldIdentifiactionId { get; set; } = "";
        public string OldIdentifiactionNo { get; set; } = "";
        public string OldGender { get; set; } = "";
        public string OldDOB { get; set; } = "";
        public string OldFatherName { get; set; } = "";
        public string OldMotherName { get; set; } = "";
        public string OldCountry { get; set; } = "";
        public string OldState { get; set; } = "";
        public string OldDistrict { get; set; } = "";
        public string OldReligion { get; set; } = "";
        public string OldMaritalStatus { get; set; } = "";
        public string OldCategory { get; set; } = "";
        public string OldCorrAddress { get; set; } = "";
        public string OldPermanentAddress { get; set; } = "";
        public string OldLastUpdatedBy { get; set; } = "";
        public string OldLastUpdatedOn { get; set; } = "";
        public string OldLastUpdatedFrom { get; set; } = "";

        public PersonalDetails()
        {

        }
        public PersonalDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.IdentifiactionId = dr["IdentifiactionId"] == DBNull.Value ? "" : dr["IdentifiactionId"].ToString();
            this.IdentifiactionNo = dr["IdentifiactionNo"] == DBNull.Value ? "" : dr["IdentifiactionNo"].ToString();
            this.Gender = dr["Gender"] == DBNull.Value ? "" : dr["Gender"].ToString();
            this.DOB = dr["DOB"] == DBNull.Value ? "" : dr["DOB"].ToString();
            this.FatherName = dr["FatherName"] == DBNull.Value ? "" : dr["FatherName"].ToString();
            this.MotherName = dr["MotherName"] == DBNull.Value ? "" : dr["MotherName"].ToString();
            this.Country = dr["Country"] == DBNull.Value ? "" : dr["Country"].ToString();
            this.State = dr["State"] == DBNull.Value ? "" : dr["State"].ToString();
            this.District = dr["District"] == DBNull.Value ? "" : dr["District"].ToString();
            this.Religion = dr["Religion"] == DBNull.Value ? "" : dr["Religion"].ToString();
            this.MaritalStatus = dr["MaritalStatus"] == DBNull.Value ? "" : dr["MaritalStatus"].ToString();
            this.Category = dr["Category"] == DBNull.Value ? "" : dr["Category"].ToString();
            this.CorrAddress = dr["CorrAddress"] == DBNull.Value ? "" : dr["CorrAddress"].ToString();
            this.PermanentAddress = dr["PermanentAddress"] == DBNull.Value ? "" : dr["PermanentAddress"].ToString();
            this.LastUpdatedBy = dr["LastUpdatedBy"] == DBNull.Value ? "" : dr["LastUpdatedBy"].ToString();
            this.LastUpdatedOn = dr["LastUpdatedOn"] == DBNull.Value ? "" : dr["LastUpdatedOn"].ToString();
            this.LastUpdatedFrom = dr["LastUpdatedFrom"] == DBNull.Value ? "" : dr["LastUpdatedFrom"].ToString();

            this.OldId = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.OldUserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.OldIdentifiactionId = dr["IdentifiactionId"] == DBNull.Value ? "" : dr["IdentifiactionId"].ToString();
            this.OldIdentifiactionNo = dr["IdentifiactionNo"] == DBNull.Value ? "" : dr["IdentifiactionNo"].ToString();
            this.OldGender = dr["Gender"] == DBNull.Value ? "" : dr["Gender"].ToString();
            this.OldDOB = dr["DOB"] == DBNull.Value ? "" : dr["DOB"].ToString();
            this.OldFatherName = dr["FatherName"] == DBNull.Value ? "" : dr["FatherName"].ToString();
            this.OldMotherName = dr["MotherName"] == DBNull.Value ? "" : dr["MotherName"].ToString();
            this.OldCountry = dr["Country"] == DBNull.Value ? "" : dr["Country"].ToString();
            this.OldState = dr["State"] == DBNull.Value ? "" : dr["State"].ToString();
            this.OldDistrict = dr["District"] == DBNull.Value ? "" : dr["District"].ToString();
            this.OldReligion = dr["Religion"] == DBNull.Value ? "" : dr["Religion"].ToString();
            this.OldMaritalStatus = dr["MaritalStatus"] == DBNull.Value ? "" : dr["MaritalStatus"].ToString();
            this.OldCategory = dr["Category"] == DBNull.Value ? "" : dr["Category"].ToString();
            this.OldCorrAddress = dr["CorrAddress"] == DBNull.Value ? "" : dr["CorrAddress"].ToString();
            this.OldPermanentAddress = dr["PermanentAddress"] == DBNull.Value ? "" : dr["PermanentAddress"].ToString();
            this.OldLastUpdatedBy = dr["LastUpdatedBy"] == DBNull.Value ? "" : dr["LastUpdatedBy"].ToString();
            this.OldLastUpdatedOn = dr["LastUpdatedOn"] == DBNull.Value ? "" : dr["LastUpdatedOn"].ToString();
            this.OldLastUpdatedFrom = dr["LastUpdatedFrom"] == DBNull.Value ? "" : dr["LastUpdatedFrom"].ToString();
        }
    }

    public class EducationDetailsProfile
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Education { get; set; } = "";
        public string University { get; set; } = "";
        public string UniversityOther { get; set; } = "";
        public string Course { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string CourseType { get; set; } = "";
        public string CourseFrom { get; set; } = "";
        public string CourseTo { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";
        public string Percentage { get; set; } = "";

        public EducationDetailsProfile()
        {

        }

        public EducationDetailsProfile(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Education = dr["Education"] == DBNull.Value ? "" : dr["Education"].ToString();
            this.University = dr["University"] == DBNull.Value ? "" : dr["University"].ToString();
            this.Course = dr["Course"] == DBNull.Value ? "" : dr["Course"].ToString();
            this.Specialization = dr["Specialization"] == DBNull.Value ? "" : dr["Specialization"].ToString();
            this.CourseType = dr["CourseType"] == DBNull.Value ? "" : dr["CourseType"].ToString();
            this.CourseFrom = dr["CourseFrom"] == DBNull.Value ? "" : dr["CourseFrom"].ToString();
            this.CourseTo = dr["CourseTo"] == DBNull.Value ? "" : dr["CourseTo"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
            this.Percentage = dr["Percentage"] == DBNull.Value ? "" : dr["Percentage"].ToString();
        }
    }

    public class ExperienceDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string ExperienceType { get; set; } = "";
        public string Position { get; set; } = "";
        public string GrossSalary { get; set; } = "";
        public string Organization { get; set; } = "";
        public string ExpFrom { get; set; } = "";
        public string IsCurrent { get; set; } = "";
        public string ExpTo { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";
        public string Location { get; set; } = "";
        public string WorkedFromMonth { get; set; } = "";
        public string WorkedFromYear { get; set; } = "";
        public string WorkedTillMonth { get; set; } = "";
        public string WorkedTillYear { get; set; } = "";
        public string Responsibilities { get; set; } = "";

        public ExperienceDetails()
        {

        }
        public ExperienceDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.ExperienceType = dr["ExperienceType"] == DBNull.Value ? "" : dr["ExperienceType"].ToString();
            this.Position = dr["Position"] == DBNull.Value ? "" : dr["Position"].ToString();
            this.GrossSalary = dr["GrossSalary"] == DBNull.Value ? "" : dr["GrossSalary"].ToString();
            this.Organization = dr["Organization"] == DBNull.Value ? "" : dr["Organization"].ToString();
            this.ExpFrom = dr["ExpFrom"] == DBNull.Value ? "" : dr["ExpFrom"].ToString();
            this.IsCurrent = dr["IsCurrent"] == DBNull.Value ? "" : dr["IsCurrent"].ToString();
            this.ExpTo = dr["ExpTo"] == DBNull.Value ? "" : dr["ExpTo"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
            this.Location = dr["Location"] == DBNull.Value ? "" : dr["Location"].ToString();
            this.WorkedFromMonth = dr["WorkedFromMonth"] == DBNull.Value ? "" : dr["WorkedFromMonth"].ToString();
            this.WorkedFromYear = dr["WorkedFromYear"] == DBNull.Value ? "" : dr["WorkedFromYear"].ToString();
            this.WorkedTillMonth = dr["WorkedTillMonth"] == DBNull.Value ? "" : dr["WorkedTillMonth"].ToString();
            this.WorkedTillYear = dr["WorkedTillYear"] == DBNull.Value ? "" : dr["WorkedTillYear"].ToString();
            this.Responsibilities = dr["Responsibilities"] == DBNull.Value ? "" : dr["Responsibilities"].ToString();
        }
    }

    public class SkillsDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string SkillName { get; set; } = "";
        public string Version { get; set; } = "";
        public string LastUsed { get; set; } = "";
        public string ExpYear { get; set; } = "";
        public string ExpMonth { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public SkillsDetails()
        {

        }
        public SkillsDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.SkillName = dr["SkillName"] == DBNull.Value ? "" : dr["SkillName"].ToString();
            this.Version = dr["Version"] == DBNull.Value ? "" : dr["Version"].ToString();
            this.LastUsed = dr["LastUsed"] == DBNull.Value ? "" : dr["LastUsed"].ToString();
            this.ExpYear = dr["ExpYear"] == DBNull.Value ? "" : dr["ExpYear"].ToString();
            this.ExpMonth = dr["ExpMonth"] == DBNull.Value ? "" : dr["ExpMonth"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }
    }

    public class LeadershipDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string LeadershipRole { get; set; } = "";
        public string TeamSize { get; set; } = "";
        public string DurationFrom { get; set; } = "";
        public string DurationTo { get; set; } = "";
        public string Description { get; set; } = "";
        public string LeavingReason { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public LeadershipDetails()
        {

        }

        public LeadershipDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.LeadershipRole = dr["LeadershipRole"] == DBNull.Value ? "" : dr["LeadershipRole"].ToString();
            this.TeamSize = dr["TeamSize"] == DBNull.Value ? "" : dr["TeamSize"].ToString();
            this.DurationFrom = dr["DurationFrom"] == DBNull.Value ? "" : dr["DurationFrom"].ToString();
            this.DurationTo = dr["DurationTo"] == DBNull.Value ? "" : dr["DurationTo"].ToString();
            this.Description = dr["Description"] == DBNull.Value ? "" : dr["Description"].ToString();
            this.LeavingReason = dr["LeavingReason"] == DBNull.Value ? "" : dr["LeavingReason"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }
    }

    public class AchievementDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Year { get; set; } = "";
        public string Title { get; set; } = "";
        public string Level { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";
        public string OtherDetails { get; set; } = "";
        public string PositionScored { get; set; } = "";
        public string EventDate { get; set; } = "";
        public string EventOrganiser { get; set; } = "";
        public string EventAddress { get; set; } = "";
        public string Category { get; set; } = "";

        public AchievementDetails()
        {

        }

        public AchievementDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Year = dr["Year"] == DBNull.Value ? "" : dr["Year"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.Level = dr["Level"] == DBNull.Value ? "" : dr["Level"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
            this.OtherDetails = dr["OtherDetails"] == DBNull.Value ? "" : dr["OtherDetails"].ToString();
            this.Category = dr["Category"] == DBNull.Value ? "" : dr["Category"].ToString();
            this.EventDate = dr["EventDate"] == DBNull.Value ? "" : dr["EventDate"].ToString();
            this.EventAddress = dr["EventAddress"] == DBNull.Value ? "" : dr["EventAddress"].ToString();
            this.EventOrganiser = dr["EventOrganiser"] == DBNull.Value ? "" : dr["EventOrganiser"].ToString();
        }
    }

    public class StrengthWeakness
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Category { get; set; } = "";
        public string Title { get; set; } = "";
        public string Details { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public StrengthWeakness()
        {

        }

        public StrengthWeakness(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Category = dr["Category"] == DBNull.Value ? "" : dr["Category"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.Details = dr["Details"] == DBNull.Value ? "" : dr["Details"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }

    }

    public class AwardsAndRecognition
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Category { get; set; } = "";
        public string AwardStatus { get; set; } = "";
        public string Year { get; set; } = "";
        public string OtherDetails { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public AwardsAndRecognition()
        {

        }

        public AwardsAndRecognition(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Category = dr["Category"] == DBNull.Value ? "" : dr["Category"].ToString();
            this.AwardStatus = dr["AwardStatus"] == DBNull.Value ? "" : dr["AwardStatus"].ToString();
            this.Year = dr["Year"] == DBNull.Value ? "" : dr["Year"].ToString();
            this.OtherDetails = dr["OtherDetails"] == DBNull.Value ? "" : dr["OtherDetails"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }
    }

    public class Membership
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Details { get; set; } = "";
        public string FromYear { get; set; } = "";
        public string ToYear { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public Membership()
        {

        }

        public Membership(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Details = dr["Details"] == DBNull.Value ? "" : dr["Details"].ToString();
            this.FromYear = dr["FromYear"] == DBNull.Value ? "" : dr["FromYear"].ToString();
            this.ToYear = dr["ToYear"] == DBNull.Value ? "" : dr["ToYear"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }

    }

    public class Projects
    {

        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Title { get; set; } = "";
        public string ClientName { get; set; } = "";
        public string ProjectStatus { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Detail { get; set; } = "";
        public string Status { get; set; } = "";
        public string WorkedFromMonth { get; set; } = "";
        public string WorkedFromYear { get; set; } = "";
        public string WorkedTillMonth { get; set; } = "";
        public string WorkedTillYear { get; set; } = "";
        public string ProjectLevel { get; set; } = "";
        public int TeamSize { get; set; } = 0;
        public string ProjectRole { get; set; } = "";
        public string ToolsTech { get; set; } = "";

        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public Projects()
        {

        }

        public Projects(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.ClientName = dr["ClientName"] == DBNull.Value ? "" : dr["ClientName"].ToString();
            this.ProjectStatus = dr["ProjectStatus"] == DBNull.Value ? "" : dr["ProjectStatus"].ToString();
            this.Duration = dr["Duration"] == DBNull.Value ? "" : dr["Duration"].ToString();
            this.Detail = dr["Detail"] == DBNull.Value ? "" : dr["Detail"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.WorkedFromMonth = dr["WorkedFromMonth"] == DBNull.Value ? "" : dr["WorkedFromMonth"].ToString();
            this.WorkedFromYear = dr["WorkedFromYear"] == DBNull.Value ? "" : dr["WorkedFromYear"].ToString();
            this.WorkedTillMonth = dr["WorkedTillMonth"] == DBNull.Value ? "" : dr["WorkedTillMonth"].ToString();
            this.WorkedTillYear = dr["WorkedTillYear"] == DBNull.Value ? "" : dr["WorkedTillYear"].ToString();
            this.ProjectLevel = dr["ProjectLevel"] == DBNull.Value ? "" : dr["ProjectLevel"].ToString();
            this.TeamSize = dr["TeamSize"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TeamSize"]);
            this.ToolsTech = dr["ToolsTech"] == DBNull.Value ? "" : dr["ToolsTech"].ToString();
            this.ProjectRole = dr["ProjectRole"] == DBNull.Value ? "" : dr["ProjectRole"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }
    }

    public class ConsultancyDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Amount { get; set; } = "";
        public string FromYear { get; set; } = "";
        public string ToYear { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public ConsultancyDetails()
        {

        }

        public ConsultancyDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.Amount = dr["Amount"] == DBNull.Value ? "" : dr["Amount"].ToString();
            this.FromYear = dr["FromYear"] == DBNull.Value ? "" : dr["FromYear"].ToString();
            this.ToYear = dr["ToYear"] == DBNull.Value ? "" : dr["ToYear"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }
    }

    public class Patents
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Scope { get; set; } = "";
        public string Agency { get; set; } = "";
        public string Stage { get; set; } = "";
        public string ApplicationNo { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public Patents()
        {

        }

        public Patents(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.Scope = dr["Scope"] == DBNull.Value ? "" : dr["Scope"].ToString();
            this.Agency = dr["Agency"] == DBNull.Value ? "" : dr["Agency"].ToString();
            this.Stage = dr["Stage"] == DBNull.Value ? "" : dr["Stage"].ToString();
            this.ApplicationNo = dr["ApplicationNo"] == DBNull.Value ? "" : dr["ApplicationNo"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }

    }

    public class ResearchSummary
    {
        public string DocumentType { get; set; }
        public string Type { get; set; }
        public string TotalPapers { get; set; }
        public string FirstAuthor { get; set; }
        public string AnotherAuthor { get; set; }
    }

    public class Books
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Publisher { get; set; } = "";
        public string BookYear { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public Books()
        {

        }

        public Books(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.Publisher = dr["Publisher"] == DBNull.Value ? "" : dr["Publisher"].ToString();
            this.BookYear = dr["BookYear"] == DBNull.Value ? "" : dr["BookYear"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }
    }

    public class ResearchApproval : UserDetails
    {
        public List<ResearchDetails> researchPapers { get; set; } = new List<ResearchDetails>();
    }

    public class SalaryDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string CurrentSalary { get; set; } = "";
        public string ExpectedSalary { get; set; } = "";
        public string DOJ { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";


        public string PrevCurrentSalary { get; set; } = "";
        public string PrevExpectedSalary { get; set; } = "";
        public string PrevDOJ { get; set; } = "";
        public string PrevDOJShow { get; set; } = "";
        public bool IsSalaryFound { get; set; } = false;

        public SalaryDetails()
        {

        }

        public SalaryDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.CurrentSalary = dr["CurrentSalary"] == DBNull.Value ? "" : dr["CurrentSalary"].ToString();
            this.ExpectedSalary = dr["ExpectedSalary"] == DBNull.Value ? "" : dr["ExpectedSalary"].ToString();
            this.DOJ = dr["DOJ"] == DBNull.Value ? "" : dr["DOJ"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();

            this.PrevCurrentSalary = dr["CurrentSalary"] == DBNull.Value ? "" : dr["CurrentSalary"].ToString();
            this.PrevExpectedSalary = dr["ExpectedSalary"] == DBNull.Value ? "" : dr["ExpectedSalary"].ToString();
            this.PrevDOJ = dr["DOJ"] == DBNull.Value ? "" : dr["DOJ"].ToString();
            this.PrevDOJShow = dr["PrevDOJShow"] == DBNull.Value ? "" : dr["PrevDOJShow"].ToString();
            this.IsSalaryFound = true;
        }
    }

    public class ResearchDetails
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Type { get; set; } = "";
        public string DocumentType { get; set; } = "";
        public string Title { get; set; } = "";
        public string AuthorPosition { get; set; } = "";
        public string PublicationLink { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";
        public string ApprovalStatus { get; set; } = "";
        public string ActionBy { get; set; } = "";
        public string ActionOn { get; set; } = "";
        public string ActionRemark { get; set; } = "";
        public string Document { get; set; } = "";

        public List<ResearchSummary> ResearchSummary { get; set; } = new List<ResearchSummary>();

        public ResearchDetails()
        {

        }

        public ResearchDetails(DataRow dr, bool resSummary)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Type = dr["Type"] == DBNull.Value ? "" : dr["Type"].ToString();
            this.DocumentType = dr["DocumentType"] == DBNull.Value ? "" : dr["DocumentType"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.AuthorPosition = dr["AuthorPosition"] == DBNull.Value ? "" : dr["AuthorPosition"].ToString();
            this.PublicationLink = dr["PublicationLink"] == DBNull.Value ? "" : dr["PublicationLink"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
            this.ApprovalStatus = dr["ApprovalStatus"] == DBNull.Value ? "" : dr["ApprovalStatus"].ToString();
            this.ActionBy = dr["ActionBy"] == DBNull.Value ? "" : dr["ActionBy"].ToString();
            this.ActionOn = dr["ActionOn"] == DBNull.Value ? "" : dr["ActionOn"].ToString();
            this.ActionRemark = dr["ActionRemark"] == DBNull.Value ? "" : dr["ActionRemark"].ToString();
            this.Document = dr["Document"] == DBNull.Value ? "" : dr["Document"].ToString();
            //if (resSummary)
            //{
            //    this.ResearchSummary = GetResearchSummary(this.UserId);
            //}
        }
    }

    public class ResearchPaperDetails
    {

        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string ResearchId { get; set; } = "";
        public string Type { get; set; } = "";
        public string DocumentType { get; set; } = "";
        public string Link { get; set; } = "";
        public string AuthorPosition { get; set; } = "";
        public string AsFirstAuthor { get; set; } = "";
        public string AsOtherAuthor { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public ResearchPaperDetails()
        {

        }

        public ResearchPaperDetails(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.ResearchId = dr["ResearchId"] == DBNull.Value ? "" : dr["ResearchId"].ToString();
            this.Type = dr["Type"] == DBNull.Value ? "" : dr["Type"].ToString();
            this.DocumentType = dr["DocumentType"] == DBNull.Value ? "" : dr["DocumentType"].ToString();
            this.Link = dr["PublicationLink"] == DBNull.Value ? "" : dr["PublicationLink"].ToString();
            this.AuthorPosition = dr["AuthorPosition"] == DBNull.Value ? "" : dr["AuthorPosition"].ToString();
            this.AsFirstAuthor = dr["AsFirstAuthor"] == DBNull.Value ? "" : dr["AsFirstAuthor"].ToString();
            this.AsOtherAuthor = dr["AsOtherAuthor"] == DBNull.Value ? "" : dr["AsOtherAuthor"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();
        }

    }

    public class EmpResearchDetails
    {
        public string ReferenceNo { get; set; }
        public string Title { get; set; }
        public string DocumentType { get; set; }
        public string Source { get; set; }
        public string PublicationType { get; set; }
        public string PublicationDate { get; set; }
        public string Year { get; set; }
        public string TotalAuthors { get; set; }
        public string Link { get; set; }
        public bool Sel { get; set; }

        public EmpResearchDetails()
        {

        }

        public EmpResearchDetails(DataRow dr)
        {
            this.ReferenceNo = dr["ReferenceNo"] == DBNull.Value ? "" : dr["ReferenceNo"].ToString();
            this.Title = dr["Title"] == DBNull.Value ? "" : dr["Title"].ToString();
            this.DocumentType = dr["DocumentType"] == DBNull.Value ? "" : dr["DocumentType"].ToString();
            this.Source = dr["Source"] == DBNull.Value ? "" : dr["Source"].ToString();
            this.PublicationType = dr["PublicationType"] == DBNull.Value ? "" : dr["PublicationType"].ToString();
            this.PublicationDate = dr["PublicationDate"] == DBNull.Value ? "" : dr["PublicationDate"].ToString();
            this.Year = dr["Year"] == DBNull.Value ? "" : dr["Year"].ToString();
            this.TotalAuthors = dr["TotalAuthors"] == DBNull.Value ? "" : dr["TotalAuthors"].ToString();
            this.Link = dr["Link"] == DBNull.Value ? "" : dr["Link"].ToString();
            this.Sel = false;
        }
    }

    public class CurrentOpenings
    {
        public string Id { get; set; } = "";
        public string GroupNo { get; set; } = "";
        public string AdvertisementNo { get; set; } = "";
        public string AdvertisementDate { get; set; } = "";
        public string ForPost { get; set; } = "";
        public string ForDepartment { get; set; } = "";
        public string EndOn { get; set; } = "";
        public string Status { get; set; } = "";
        public string High { get; set; } = "";
        public string Inter { get; set; } = "";
        public string Grad { get; set; } = "";
        public string Post { get; set; } = "";
        public string TeachingExp { get; set; } = "";
        public string NonTeachingExp { get; set; } = "";
        public string PostPHD { get; set; } = "";
        public string FromQual { get; set; } = "";
        public string ToQual { get; set; } = "";
        public string PHDMin { get; set; } = "";
        public string Comment { get; set; } = "";
        public string RecMode { get; set; } = "";
        public string MyType { get; set; } = "";
        public string AdvertisementDateShow { get; set; } = "";
        public string EndOnShow { get; set; } = "";
        public string Specialization { get; set; } = "";
        public CurrentOpenings()
        {

        }
        public CurrentOpenings(DataRow dr, string UserId)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.GroupNo = dr["GroupNo"] == DBNull.Value ? "" : dr["GroupNo"].ToString();
            this.AdvertisementNo = dr["AdvertisementNo."] == DBNull.Value ? "" : dr["AdvertisementNo."].ToString();
            this.AdvertisementDate = dr["AdvertisementDate"] == DBNull.Value ? "" : dr["AdvertisementDate"].ToString();
            this.ForPost = dr["ForPost"] == DBNull.Value ? "" : dr["ForPost"].ToString();
            this.ForDepartment = dr["ForDepartment"] == DBNull.Value ? "" : dr["ForDepartment"].ToString();
            this.EndOn = dr["EndOn"] == DBNull.Value ? "" : dr["EndOn"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.High = dr["High"] == DBNull.Value ? "" : dr["High"].ToString();
            this.Inter = dr["Inter"] == DBNull.Value ? "" : dr["Inter"].ToString();
            this.Grad = dr["Grad"] == DBNull.Value ? "" : dr["Grad"].ToString();
            this.Post = dr["Post"] == DBNull.Value ? "" : dr["Post"].ToString();
            this.TeachingExp = dr["TeachingExp"] == DBNull.Value ? "" : dr["TeachingExp"].ToString();
            this.NonTeachingExp = dr["NonTeachingExp"] == DBNull.Value ? "" : dr["NonTeachingExp"].ToString();
            this.PostPHD = dr["PostPHD"] == DBNull.Value ? "" : dr["PostPHD"].ToString();
            this.FromQual = dr["FromQual"] == DBNull.Value ? "" : dr["FromQual"].ToString();
            this.ToQual = dr["ToQual"] == DBNull.Value ? "" : dr["ToQual"].ToString();
            this.PHDMin = dr["PHDMin"] == DBNull.Value ? "" : dr["PHDMin"].ToString();
            this.Comment = dr["Comment"] == DBNull.Value ? "" : dr["Comment"].ToString();
            this.RecMode = dr["RecMode"] == DBNull.Value ? "" : dr["RecMode"].ToString();
            this.MyType = dr["MyType"] == DBNull.Value ? "" : dr["MyType"].ToString();
            this.AdvertisementDateShow = dr["AdvertisementDateShow"] == DBNull.Value ? "" : dr["AdvertisementDateShow"].ToString();
            this.EndOnShow = dr["EndOnShow"] == DBNull.Value ? "" : dr["EndOnShow"].ToString();
            this.Specialization = dr["Specialization"] == DBNull.Value ? "" : dr["Specialization"].ToString();
        }
    }


    public class OnlineProfiles
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string ProfileType { get; set; } = "";
        public string ProfileUrl { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";
        public OnlineProfiles()
        {
        }
        public OnlineProfiles(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.ProfileType = dr["ProfileType"] == DBNull.Value ? "" : dr["ProfileType"].ToString();
            this.ProfileUrl = dr["ProfileUrl"] == DBNull.Value ? "" : dr["ProfileUrl"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
        }
    }


    public class ExternalCertification
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string CertificationName { get; set; } = "";
        public string CertificationProvider { get; set; } = "";
        public string CertificationUrl { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";

        public ExternalCertification()
        {
        }

        public ExternalCertification(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.CertificationName = dr["CertificationName"] == DBNull.Value ? "" : dr["CertificationName"].ToString();
            this.CertificationProvider = dr["CertificationProvider"] == DBNull.Value ? "" : dr["CertificationProvider"].ToString();
            this.CertificationUrl = dr["CertificationUrl"] == DBNull.Value ? "" : dr["CertificationUrl"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
        }
    }

    public class KeySkills
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Skill { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmitBy { get; set; } = "";
        public string SubmitOn { get; set; } = "";
        public string SubmitFrom { get; set; } = "";
        public string UpdatedBy { get; set; } = "";
        public string UpdatedOn { get; set; } = "";
        public string UpdatedFrom { get; set; } = "";
        public string DeleteBy { get; set; } = "";
        public string DeleteOn { get; set; } = "";
        public string DeleteFrom { get; set; } = "";
        
        public KeySkills()
        {

        }

        public KeySkills(DataRow dr)
        {
            this.Id = dr["Id"] == DBNull.Value ? "" : dr["Id"].ToString();
            this.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
            this.Skill = dr["Skill"] == DBNull.Value ? "" : dr["Skill"].ToString();
            this.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
            this.SubmitBy = dr["SubmitBy"] == DBNull.Value ? "" : dr["SubmitBy"].ToString();
            this.SubmitOn = dr["SubmitOn"] == DBNull.Value ? "" : dr["SubmitOn"].ToString();
            this.SubmitFrom = dr["SubmitFrom"] == DBNull.Value ? "" : dr["SubmitFrom"].ToString();
            this.UpdatedBy = dr["UpdatedBy"] == DBNull.Value ? "" : dr["UpdatedBy"].ToString();
            this.UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? "" : dr["UpdatedOn"].ToString();
            this.UpdatedFrom = dr["UpdatedFrom"] == DBNull.Value ? "" : dr["UpdatedFrom"].ToString();
            this.DeleteBy = dr["DeleteBy"] == DBNull.Value ? "" : dr["DeleteBy"].ToString();
            this.DeleteOn = dr["DeleteOn"] == DBNull.Value ? "" : dr["DeleteOn"].ToString();
            this.DeleteFrom = dr["DeleteFrom"] == DBNull.Value ? "" : dr["DeleteFrom"].ToString();

        }
    }

    public class EligibilityChecks
    {
        public string Category { get; set; } = "";
        public string Status { get; set; } = "";
        public string Text { get; set; } = "";

        public EligibilityChecks()
        {

        }

        public EligibilityChecks(string Category, string Status, string Text)
        {
            this.Category = Category;
            this.Status = Status;
            this.Text = Text;
        }

    }

    public class QualificationsOrder
    {
        public string Order { get; set; } = "";
        public string Qualification { get; set; } = "";

        public QualificationsOrder()
        {

        }
        public QualificationsOrder(DataRow dr)
        {
            this.Order = dr["Order"] == DBNull.Value ? "" : dr["Order"].ToString();
            this.Qualification = dr["Qualification"] == DBNull.Value ? "" : dr["Qualification"].ToString();
        }

    }
    public class UserDetails
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Mobile { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Role { get; set; } = "";
        public string IsRegular { get; set; }
        public string EmpCode { get; set; }
        public string OfficialEmail { get; set; }
        public string EmpType { get; set; }
    }
    public class RegisterForm : UserDetails
    {
        public string Password { get; set; }
    }

    public class LoginCred
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class Constants
    {
        public const string Error = "Error";
        public const string Success = "Success";
        public const string Logout = "Logout";
    }

    public class SQLParameters
    {
        public string Column { get; set; }
        public string Value { get; set; }

        public SQLParameters() { }
        public SQLParameters(string column, string value)
        {
            Column = column;
            Value = value;
        }
    }

    public class GeoLocations
    {
        public string Country { get; set; } = "";
        public string State { get; set; } = "";
        public string District { get; set; } = "";

        public GeoLocations()
        {

        }

        public GeoLocations(DataRow dr)
        {
            this.Country = dr["Country"] == DBNull.Value ? "" : dr["Country"].ToString();
            this.State = dr["State"] == DBNull.Value ? "" : dr["State"].ToString();
            this.District = dr["District"] == DBNull.Value ? "" : dr["District"].ToString();
        }
    }

    public class DBConnect
    {
        public static MySqlConnection MyConnectionString(string type)
        {
            using (MySqlConnection m = new MySqlConnection())
            {
                if (type == "Student")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString;
                }
                return m;
            }
        }

        public static DataTable Select(string query, List<SQLParameters> parameters, string connectionName)
        {
            using (MySqlConnection conn = MyConnectionString(connectionName))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    foreach (var item in parameters)
                    {
                        cmd.Parameters.AddWithValue(item.Column, item.Value);
                    }
                    cmd.CommandTimeout = 3600;
                    DataTable dt = new DataTable();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                    return dt;
                }
            }
        }

        public static int DeleteInsertUpdate(string query, List<SQLParameters> parameres, string connectionName)
        {
            using (MySqlConnection conn = DBConnect.MyConnectionString(connectionName))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    foreach (var item in parameres)
                    {
                        cmd.Parameters.AddWithValue(item.Column, item.Value);
                    }
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                return 1;
            }
        }
    }
}